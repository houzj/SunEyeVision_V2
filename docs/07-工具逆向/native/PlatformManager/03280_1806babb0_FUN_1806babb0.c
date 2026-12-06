
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806babb0(longlong param_1,longlong *param_2,longlong param_3)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_88 [32];
  longlong lStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  *(undefined4 *)(param_1 + 0x18) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(param_1 + 0x28) = 0;
  lStack_68 = param_1;
  plVar1 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  uVar2 = (**(code **)(*plVar1 + 0x2d0))(plVar1,param_2,param_3);
  *(undefined8 *)(param_1 + 8) = uVar2;
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  FUN_180577de0(&uStack_58,&UNK_180762170,3);
  lVar3 = FUN_1806d5a70(*(undefined8 *)(param_3 + 0x68),&uStack_58);
  FUN_1806bdc80(param_1 + 0x10,
                *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar3 + 0x3c) * 4));
  if (0xf < uStack_40) {
    func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
  }
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  FUN_180577de0(&uStack_58,&UNK_1807e7858,5);
  lVar3 = FUN_1806d5a70(*(undefined8 *)(param_3 + 0x68),&uStack_58);
  *(undefined4 *)(param_1 + 0x28) =
       *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar3 + 0x3c) * 4);
  if (0xf < uStack_40) {
    func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
  }
  (**(code **)(**(longlong **)(param_1 + 8) + 0x58))(*(longlong **)(param_1 + 8),param_1);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_88);
  return;
}

