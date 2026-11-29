// FinanceOverhaul.Core: BuildingFraming, BuildingKey, BusinessSite, HomeLoss, LocalCompany,
//   Strings
using FinanceOverhaul.Core;
using UnityEngine; // Vector3

// Game classes used without a using (global namespace, Assembly-CSharp): Building, BuildingManager,
//   CameraController, DefaultTool, DistrictManager, InstanceID, NetManager, NetSegment,
//   ToolsModifierControl

namespace FinanceOverhaul
{
    /// <summary>
    /// Shows a local company's headquarters: the camera moves to the building, near enough to see it
    /// whole, and the building's own info panel opens, as a click on it would. Shared by the IPO
    /// dialog (View headquarters, with fireworks) and the Invest dialog (View headquarters).
    /// </summary>
    internal static class CompanyHome
    {
        /// <summary>The company's headquarters is the building it was (not lost or replaced).</summary>
        public static bool Stands(LocalCompany company)
        {
            if (company == null || company.Home.Id == 0)
            {
                return false;
            }

            Building home = BuildingManager.instance.m_buildings.m_buffer[company.Home.Id];
            return home.m_buildIndex == company.Home.BuildIndex
                && (home.m_flags & Building.Flags.Created) != 0;
        }

        /// <summary>False when the company has no standing headquarters (lost, rebuilding).</summary>
        public static bool Show(LocalCompany company, bool fireworks)
        {
            if (company == null || !ShowBuilding(company.Home))
            {
                return false;
            }

            if (fireworks)
            {
                IpoFireworks.Over(company.Home.Id, company.Home.BuildIndex);
            }

            return true;
        }

        /// <summary>
        /// The camera moves to a building, near enough to see it whole, and its info panel opens
        /// (a company's headquarters, a building offered to take one in). False if it is gone.
        /// </summary>
        public static bool ShowBuilding(BuildingKey key)
        {
            CameraController camera = ToolsModifierControl.cameraController;
            if (camera == null || key.Id == 0)
            {
                return false;
            }

            Building home = BuildingManager.instance.m_buildings.m_buffer[key.Id];
            if (home.m_buildIndex != key.BuildIndex)
            {
                return false;
            }

            var id = new InstanceID { Building = key.Id };
            camera.SetTarget(id, home.m_position, true);
            // Near enough to see the building whole, whatever its size.
            Vector3 size = home.Info == null ? Vector3.zero : home.Info.m_size;
            camera.m_targetSize = BuildingFraming.Distance(
                home.Width * 8f,
                home.Length * 8f,
                size.y
            );
            camera.m_targetAngle.y = BuildingFraming.Pitch(size.y);

            // And the building's own info panel, as a click on it would open.
            DefaultTool.OpenWorldInfoPanel(id, home.m_position);
            ModLog.Info("company home: showing building " + key.Id);
            return true;
        }

        /// <summary>How a company's headquarters was lost, read from the building now.</summary>
        public static HomeLoss Loss(LocalCompany company)
        {
            Building b = BuildingManager.instance.m_buildings.m_buffer[company.Home.Id];
            if (
                b.m_buildIndex != company.Home.BuildIndex
                || (b.m_flags & Building.Flags.Created) == 0
            )
            {
                return HomeLoss.Demolished;
            }

            if ((b.m_flags & Building.Flags.BurnedDown) != 0)
            {
                return HomeLoss.BurnedDown;
            }

            if ((b.m_flags & Building.Flags.Collapsed) != 0)
            {
                return HomeLoss.Collapsed;
            }

            if ((b.m_flags & Building.Flags.Abandoned) != 0)
            {
                return HomeLoss.Abandoned;
            }

            return company.Site == BusinessSite.Zoned ? HomeLoss.Demolished : HomeLoss.SwitchedOff;
        }

        /// <summary>"Maple Avenue, Downtown": the street and district, each left out when missing.</summary>
        public static string Place(BuildingKey key)
        {
            string street,
                cross,
                district;
            Address(key, out street, out cross, out district);
            if (string.IsNullOrEmpty(street))
            {
                return district ?? string.Empty;
            }

            return string.IsNullOrEmpty(district)
                ? street
                : Strings.Format("ipo.hq.place", street, district);
        }

        /// <summary>
        /// The street the building is reached from, the nearest cross street if there is one,
        /// and its district if it stands in one. Each is null when there is none.
        /// </summary>
        public static void Address(
            BuildingKey home,
            out string street,
            out string cross,
            out string district
        )
        {
            street = null;
            cross = null;
            district = null;
            Building building = BuildingManager.instance.m_buildings.m_buffer[home.Id];
            if (building.m_buildIndex != home.BuildIndex)
            {
                return;
            }

            byte id = DistrictManager.instance.GetDistrict(building.m_position);
            district = id == 0 ? null : DistrictManager.instance.GetDistrictName(id);

            NetManager net = NetManager.instance;
            ushort segment = building.m_accessSegment;
            if (segment == 0)
            {
                return;
            }

            street = net.GetSegmentName(segment);
            NetSegment road = net.m_segments.m_buffer[segment];
            ushort start = road.m_startNode,
                end = road.m_endNode;
            ushort near =
                (net.m_nodes.m_buffer[start].m_position - building.m_position).sqrMagnitude
                <= (net.m_nodes.m_buffer[end].m_position - building.m_position).sqrMagnitude
                    ? start
                    : end;
            for (int i = 0; i < 8; i++)
            {
                ushort other = net.m_nodes.m_buffer[near].GetSegment(i);
                if (other == 0 || other == segment)
                {
                    continue;
                }

                string name = net.GetSegmentName(other);
                if (!string.IsNullOrEmpty(name) && name != street)
                {
                    cross = name;
                    return;
                }
            }
        }
    }
}
