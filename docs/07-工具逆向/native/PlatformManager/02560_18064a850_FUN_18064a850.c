
void FUN_18064a850(longlong *param_1,longlong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  undefined1 auStackX_8 [32];
  longlong lStack_28;
  longlong lStack_20;
  undefined8 uStack_18;
  longlong *plStack_10;
  
  lVar2 = param_2 - *param_1 >> 1;
  *param_1 = *param_1 + lVar2 * 2;
  param_1[1] = param_1[1] - lVar2;
  switch((int)param_1[0xb]) {
  default:
    lStack_28 = param_1[3];
    lStack_20 = param_1[6];
    uStack_18 = 0;
    plStack_10 = param_1;
    plVar1 = (longlong *)FUN_18064b0f0(auStackX_8,&lStack_28);
    param_1[3] = *plVar1;
    return;
  case 0xd:
                    /* WARNING: Could not recover jumptable at 0x00018064a8ad. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)param_1[10])(param_1[9],param_1);
    return;
  }
}

