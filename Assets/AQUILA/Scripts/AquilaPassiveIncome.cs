using UnityEngine;
namespace Aquila { public class AquilaPassiveIncome : MonoBehaviour { public AquilaRecruitment Recruitment; public int IncomePerTick=25; public float TickSeconds=8; float timer; void Update(){timer+=Time.deltaTime;if(timer>=TickSeconds){timer=0;if(Recruitment)Recruitment.Gold+=IncomePerTick;} } } }
