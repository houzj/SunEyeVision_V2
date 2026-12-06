
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806412a0(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  longlong *plStack_48;
  undefined4 auStack_40 [2];
  longlong *plStack_38;
  undefined8 uStack_30;
  longlong **pplStack_28;
  undefined1 auStack_20 [8];
  undefined8 *puStack_18;
  ulonglong uStack_10;
  
  uStack_30 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  auStack_40[0] = 0;
  puStack_18 = param_2;
  FUN_180647d50(&plStack_38,param_2,auStack_40);
  plStack_48 = plStack_38;
  plStack_38 = (longlong *)0x0;
  pplStack_28 = &plStack_48;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  for (puVar4 = *(undefined8 **)(param_1 + 0x28); puVar4 != puVar1; puVar4 = puVar4 + 2) {
    plVar2 = (longlong *)*puVar4;
    uVar3 = (**(code **)(*plStack_48 + 0x10))(plStack_48,auStack_20);
    (**(code **)(*plVar2 + 0x20))(plVar2,uVar3);
  }
  if (plStack_48 != (longlong *)0x0) {
    (**(code **)*plStack_48)(plStack_48,1);
  }
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

