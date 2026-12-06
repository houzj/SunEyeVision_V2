
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ecc10(longlong param_1,longlong param_2,longlong param_3,int param_4,undefined4 param_5
                  )

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  undefined4 uStack_84;
  undefined8 uStack_80;
  undefined1 auStack_78 [56];
  ulonglong uStack_40;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_84 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768de0,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768de0,&UNK_1807689c8);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768de0,8);
  }
  if (*(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x10) + 0x7c) != 3) {
    lVar1 = func_0x0001806d6200(*(undefined8 *)(param_3 + 0x70),param_5);
    if (lVar1 == 0) {
      auStack_88[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_78,2,&UNK_1807685a0,0x56e);
      uVar3 = *(undefined8 *)(param_3 + 8);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768df0);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768e2c);
      uVar2 = FUN_1806e5670(uVar2,param_5);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768db0);
      uVar3 = FUN_1806e5640(uVar2,uVar3);
      func_0x0001806e5630(auStack_88,uVar3);
      FUN_1806e55d0(auStack_78);
      param_5 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
    }
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    lVar1 = func_0x0001806e6830(param_1,param_2,param_3);
    *(undefined4 *)(*(longlong *)(lVar1 + 8) + 8 + (longlong)param_4 * 4) = param_5;
  }
  else {
    FUN_180734530(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4,param_5
                 );
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

