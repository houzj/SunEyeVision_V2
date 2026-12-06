
void FUN_180149e90(longlong *param_1,longlong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  undefined1 local_res8 [32];
  longlong local_28;
  longlong local_20;
  undefined8 local_18;
  longlong *local_10;
  
  lVar2 = param_2 - *param_1 >> 1;
  *param_1 = *param_1 + lVar2 * 2;
  param_1[1] = param_1[1] - lVar2;
  switch((int)param_1[0xb]) {
  default:
    local_28 = param_1[3];
    local_20 = param_1[6];
    local_18 = 0;
    local_10 = param_1;
    plVar1 = (longlong *)FUN_18014fc30(local_res8,&local_28);
    param_1[3] = *plVar1;
    return;
  case 0xd:
                    /* WARNING: Could not recover jumptable at 0x000180149eed. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)param_1[10])(param_1[9],param_1);
    return;
  }
}

