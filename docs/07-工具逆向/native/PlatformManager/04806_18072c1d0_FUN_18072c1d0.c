
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072c1d0(longlong param_1,undefined4 param_2,undefined1 *param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined4 uStack_64;
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_64 = 0;
  lVar1 = FUN_1806d5870(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_1 + 0x18),param_2);
  if (lVar1 != 0) {
    *param_3 = (char)*(undefined4 *)(lVar1 + 0x3c);
    param_3[1] = *(int *)(lVar1 + 0x40) == 3;
    param_3[2] = *(undefined1 *)(*(longlong *)(lVar1 + 0x78) + 0x50);
    *(longlong *)(param_3 + 0x18) = lVar1;
    if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 10) {
      lVar2 = (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                        (*(longlong **)(param_1 + 0x10),*(undefined8 *)(lVar1 + 0x68));
      *(longlong *)(param_3 + 8) = lVar2;
      if (lVar2 == 0) {
        auStack_68[0] = 0;
        uVar3 = func_0x0001806e5510(auStack_58,3,&UNK_180771850,300);
        uStack_64 = 1;
        uVar4 = *(undefined8 *)(lVar1 + 8);
        uVar3 = FUN_1806e5700(uVar3,&UNK_1807718c0);
        uVar3 = FUN_1806e5700(uVar3,&UNK_180771900);
        uVar4 = FUN_1806e5640(uVar3,uVar4);
        func_0x0001806e5630(auStack_68,uVar4);
        FUN_1806e55d0(auStack_58);
      }
    }
    else if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 8) {
      *(code **)(param_3 + 8) = FUN_18072d740;
      *(undefined8 *)(param_3 + 0x10) = *(undefined8 *)(lVar1 + 0x70);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

