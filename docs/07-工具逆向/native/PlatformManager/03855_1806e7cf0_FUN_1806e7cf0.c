
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e7cf0(longlong param_1,undefined8 param_2,longlong param_3,undefined4 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768e38,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768e38,&UNK_1807689c8);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768e38,8);
  }
  if (*(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x10) + 0x7c) != 3) {
    lVar1 = func_0x0001806d6200(*(undefined8 *)(param_3 + 0x70),param_4);
    if (lVar1 == 0) {
      auStack_78[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_68,2,&UNK_1807685a0,0x597);
      uVar3 = *(undefined8 *)(param_3 + 8);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768e40);
      uVar2 = FUN_1806e5670(uVar2,param_4);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768db0);
      uVar3 = FUN_1806e5640(uVar2,uVar3);
      func_0x0001806e5630(auStack_78,uVar3);
      FUN_1806e55d0(auStack_68);
      param_4 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
    }
  }
  FUN_1806e7e50(param_1,param_2,param_3,param_4);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

