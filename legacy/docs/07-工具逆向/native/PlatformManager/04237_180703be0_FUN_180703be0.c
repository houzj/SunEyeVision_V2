
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180703be0(longlong param_1,longlong param_2,undefined8 param_3)

{
  undefined4 uVar1;
  char *pcVar2;
  char cVar3;
  char *pcVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  undefined4 uStack_84;
  undefined8 uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  pcVar2 = *(char **)(param_2 + 0x30);
  if (*(longlong *)(pcVar2 + 0x10) != 0) {
    pcVar4 = pcVar2;
    if (0xf < *(ulonglong *)(pcVar2 + 0x18)) {
      pcVar4 = *(char **)pcVar2;
    }
    if (*pcVar4 == '.') {
      uStack_84 = *(undefined4 *)(param_2 + 0x20);
      uVar5 = FUN_1805815f0(pcVar2,auStack_40,1);
      uVar5 = FUN_180703830(&uStack_78,uVar5,&uStack_84);
      cVar3 = FUN_180702160(param_1 + 0x20,uVar5,param_3);
      if (0xf < uStack_60) {
        func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
      }
      uStack_60 = 0xf;
      uStack_68 = 0;
      uStack_78 = 0;
      if (0xf < uStack_28) {
        func_0x000180745cac(auStack_40[0]);
      }
      if (cVar3 == '\0') {
        auStack_88[0] = 0;
        uVar6 = func_0x0001806e5510(&uStack_78,2,&UNK_18076b9f0,0xa0);
        uVar1 = *(undefined4 *)(param_2 + 0x20);
        uVar5 = *(undefined8 *)(param_2 + 0x18);
        uVar7 = *(undefined8 *)(param_2 + 0x30);
        uVar6 = FUN_1806e5700(uVar6,&UNK_18076bb10);
        uVar7 = FUN_1806e5640(uVar6,uVar7);
        uVar7 = FUN_1806e5700(uVar7,&UNK_18076bb50);
        uVar5 = FUN_1806e5640(uVar7,uVar5);
        uVar5 = FUN_1806e5700(uVar5,&UNK_1807cb50c);
        uVar5 = FUN_1806e5670(uVar5,uVar1);
        uVar5 = FUN_1806e5700(uVar5,&UNK_18076bb54);
        func_0x0001806e5630(auStack_88,uVar5);
        FUN_1806e55d0(&uStack_78);
      }
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

