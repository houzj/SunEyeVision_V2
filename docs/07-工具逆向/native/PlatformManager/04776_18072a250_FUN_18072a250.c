
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072a250(char *param_1)

{
  char *pcVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  char *pcVar4;
  uint uVar5;
  undefined1 auStack_b8 [32];
  undefined1 auStack_98 [4];
  uint uStack_94;
  char *pcStack_90;
  undefined8 uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined1 auStack_60 [56];
  ulonglong uStack_28;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uVar5 = 0;
  uStack_94 = 0;
  pcVar4 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pcVar4 = *(char **)param_1;
  }
  FUN_180728410(pcVar4,&pcStack_90);
  pcVar1 = pcStack_90;
  if (((*pcStack_90 + 0xbbU & 0xdf) == 0) &&
     (pcVar1 = pcStack_90 + 1, (pcStack_90[1] - 0x2bU & 0xfd) == 0)) {
    pcVar1 = pcStack_90 + 2;
  }
  pcStack_90 = pcVar1;
  if ((*pcStack_90 + 0xbaU & 0xdf) == 0) {
    pcStack_90 = pcStack_90 + 1;
  }
  if (((longlong)pcStack_90 - (longlong)pcVar4 != *(longlong *)(param_1 + 0x10)) || (*pcVar4 == '-')
     ) {
    auStack_98[0] = 0;
    uVar2 = FUN_180700a50(auStack_80,param_1);
    uStack_94 = 1;
    uVar3 = func_0x0001806e5510(auStack_60,2,&UNK_180770fe0,0x397);
    uVar5 = 3;
    uStack_94 = 3;
    uVar3 = FUN_1806e5700(uVar3,&UNK_180771020);
    uVar2 = FUN_1806e5640(uVar3,uVar2);
    func_0x0001806e5630(auStack_98,uVar2);
  }
  if ((uVar5 & 2) != 0) {
    uVar5 = uVar5 & 0xfffffffd;
    uStack_94 = uVar5;
    FUN_1806e55d0(auStack_60);
  }
  if (((uVar5 & 1) != 0) && (0xf < uStack_68)) {
    func_0x000180745cac(auStack_80[0]);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_b8);
  return;
}

