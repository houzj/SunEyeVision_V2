
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180725550(int *param_1,longlong *param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 *param_5)

{
  int iVar1;
  undefined1 *puVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  longlong **pplStack_b0;
  undefined4 uStack_a8;
  longlong alStack_a0 [2];
  undefined8 uStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  int iStack_78;
  undefined2 uStack_74;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  ulonglong uStack_60;
  ulonglong uStack_58;
  int iStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_a8 = 0;
  param_5[2] = 0;
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  *(undefined1 *)param_5 = 0;
  func_0x00018072ac10(alStack_a0);
  iVar1 = *param_1;
  plStack_88 = alStack_a0;
  uStack_80 = 0;
  iStack_78 = 0;
  uStack_74 = 1;
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  uVar4 = (ulonglong)(iVar1 * 2);
  iStack_50 = iVar1;
  if (uStack_60 < uVar4) {
    FUN_180581f70(&uStack_70,uVar4 - uStack_60,0x20);
  }
  else {
    puVar2 = &uStack_70;
    if (0xf < uStack_58) {
      puVar2 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
    }
    uStack_60 = uVar4;
    puVar2[uVar4] = 0;
  }
  uVar3 = (**(code **)(*param_2 + 0xa8))(param_2);
  pplStack_b0 = &plStack_88;
  uStack_b8 = param_4;
  FUN_180724e40(param_1,param_2,uVar3,param_3);
  if ((uStack_74._1_1_ == '\0') && (0 < iStack_78)) {
    (**(code **)(*plStack_88 + 0x10))();
  }
  if (0xf < uStack_58) {
    func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
  }
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  func_0x00018072ac50(alStack_a0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

