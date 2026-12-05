
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ec570(longlong param_1,longlong param_2,longlong param_3,undefined4 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  longlong lStack_98;
  undefined1 auStack_88 [8];
  undefined4 auStack_80 [2];
  undefined8 uStack_78;
  undefined1 auStack_70 [56];
  ulonglong uStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  auStack_80[0] = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768d68,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d68,&UNK_180768978);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d68,8);
  }
  if (*(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x10) + 0x7c) != 3) {
    lVar1 = func_0x0001806d6200(*(undefined8 *)(param_3 + 0x70),param_4);
    if (lVar1 == 0) {
      auStack_88[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_70,2,&UNK_1807685a0,0x531);
      uVar3 = *(undefined8 *)(param_3 + 8);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768d78);
      uVar2 = FUN_1806e5670(uVar2,param_4);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768db0);
      uVar3 = FUN_1806e5640(uVar2,uVar3);
      func_0x0001806e5630(auStack_88,uVar3);
      FUN_1806e55d0(auStack_70);
      param_4 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
    }
  }
  auStack_80[0] = param_4;
  if (*(char *)(param_3 + 0x44) == '\0') {
    FUN_1806e6950(param_1,param_2,param_3,auStack_80);
  }
  else {
    lStack_98 = param_3;
    FUN_180734220(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),param_4);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_b8);
  return;
}

