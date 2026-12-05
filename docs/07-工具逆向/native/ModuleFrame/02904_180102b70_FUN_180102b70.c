
void FUN_180102b70(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  longlong lVar2;
  
  if (param_2 == *(longlong **)(param_1 + 0x38)) {
    *(longlong *)(param_1 + 0x38) = (*(longlong **)(param_1 + 0x38))[10];
  }
  if (param_2 == *(longlong **)(param_1 + 0x40)) {
    *(longlong *)(param_1 + 0x40) = (*(longlong **)(param_1 + 0x40))[9];
  }
  if (param_2[9] != 0) {
    *(longlong *)(param_2[9] + 0x50) = param_2[10];
  }
  if (param_2[10] != 0) {
    *(longlong *)(param_2[10] + 0x48) = param_2[9];
  }
  param_2[10] = 0;
  param_2[9] = 0;
  param_2[2] = 0;
  lVar2 = (**(code **)(*param_2 + 0x38))(param_2);
  if (lVar2 == 0) {
    FUN_180104620(param_2[1],param_2);
  }
  plVar1 = (longlong *)param_2[0xc];
  (**(code **)(*param_2 + 0x78))(param_2,0);
                    /* WARNING: Could not recover jumptable at 0x000180102c0b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*plVar1 + 0x18))(plVar1,param_2);
  return;
}

