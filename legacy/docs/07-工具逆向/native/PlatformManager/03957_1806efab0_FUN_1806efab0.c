
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806efab0(undefined8 param_1,undefined8 param_2,int param_3,longlong param_4)

{
  char cVar1;
  undefined1 *puVar2;
  undefined8 uVar3;
  undefined *puVar4;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [8];
  undefined8 uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_20;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar1 = FUN_1807354f0();
  if (cVar1 == '\0') {
    puVar4 = (undefined *)0x0;
    if (param_3 == 0) {
      puVar4 = &UNK_180769508;
    }
    else if (param_3 == 1) {
      puVar4 = &UNK_180769510;
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
    if (param_4 != 0) {
      puVar2 = (undefined1 *)FUN_18072b6f0(auStack_58,&UNK_18076951c,param_4);
      if (&uStack_78 != puVar2) {
        if (0xf < uStack_60) {
          func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
        }
        uStack_60 = 0xf;
        uStack_68 = 0;
        uStack_78 = 0;
        FUN_180581c90(&uStack_78,puVar2);
      }
      if (0xf < uStack_40) {
        func_0x000180745cac(auStack_58[0]);
      }
    }
    auStack_88[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_58,2,&UNK_180769490,0x216);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180769528);
    uVar3 = FUN_1806e5640(uVar3,&uStack_78);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180769538);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180769550);
    uVar3 = FUN_1806e5700(uVar3,puVar4);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180769568);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180769578);
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807695b0);
    func_0x0001806e5630(auStack_88,uVar3);
    FUN_1806e55d0(auStack_58);
    if (0xf < uStack_60) {
      func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

