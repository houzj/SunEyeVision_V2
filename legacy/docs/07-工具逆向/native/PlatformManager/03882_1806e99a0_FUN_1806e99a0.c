
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e99a0(longlong param_1,longlong param_2,longlong param_3,int param_4,int param_5,
                  longlong param_6)

{
  undefined4 uVar1;
  int iVar2;
  undefined1 uVar3;
  char cVar4;
  undefined8 uVar5;
  uint uVar6;
  bool bVar7;
  undefined1 auStack_a8 [32];
  longlong lStack_88;
  undefined1 auStack_78 [4];
  uint uStack_74;
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar6 = 0;
  uStack_74 = 0;
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768ff0,&UNK_1807689c8);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != param_4) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180769008,param_4);
  }
  if (-1 < param_5) {
    bVar7 = *(int *)(*(longlong *)(param_3 + 0x78) + 0x30) != param_5;
    if (bVar7) {
      auStack_78[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_68,3,&UNK_1807685a0,0x6d4);
      uStack_74 = 1;
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768f50);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768f88);
      func_0x0001806e5630(auStack_78,uVar5);
    }
    uVar6 = (uint)bVar7;
    if (bVar7) {
      uVar6 = 0;
      FUN_1806e55d0(auStack_68);
    }
  }
  if (param_6 != 0) {
    if (*(longlong *)(param_3 + 0x68) != param_6) {
      auStack_78[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_68,3,&UNK_1807685a0,0x6d6);
      uVar6 = uVar6 | 2;
      uStack_74 = uVar6;
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768fa0);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768fd8);
      func_0x0001806e5630(auStack_78,uVar5);
    }
    if ((uVar6 & 2) != 0) {
      FUN_1806e55d0(auStack_68);
    }
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    cVar4 = func_0x0001806e3890(param_3);
    if (cVar4 != '\0') {
      if (*(char *)(param_3 + 0x44) == '\0') {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
      }
      else if (*(longlong *)(param_3 + 0x60) == 0) {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
      }
      else {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
      }
      FUN_1806fbcc0(*(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_3 / 0x90) * 4) +
                    param_2);
    }
  }
  else {
    uVar6 = *(uint *)(param_3 + 0x3c);
    uVar1 = *(undefined4 *)(param_3 + 0x38);
    iVar2 = *(int *)(param_1 + 0x34);
    uVar3 = func_0x0001806e38b0();
    lStack_88 = param_3;
    FUN_180731b70(iVar2 + param_2,uVar1,uVar6 & 0xff,uVar3);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

