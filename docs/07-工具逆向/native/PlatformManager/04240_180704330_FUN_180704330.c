
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180704330(longlong param_1,undefined8 param_2,undefined4 *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 auStack_b8 [32];
  undefined1 uStack_98;
  undefined1 auStack_88 [8];
  undefined8 uStack_80;
  undefined1 auStack_78 [16];
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  ulonglong uStack_30;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  cVar3 = func_0x000180704c20();
  if (cVar3 == '\0') {
    auStack_88[0] = 0;
    uVar4 = func_0x0001806e5510(&uStack_68,2,&UNK_18076b9f0,0x5e);
    uVar4 = FUN_1806e5700(uVar4,&UNK_18076bab8);
    uVar4 = FUN_1806e5640(uVar4,param_2);
    func_0x0001806e5630(auStack_88,uVar4);
    FUN_1806e55d0(&uStack_68);
    goto code_r0x000180704680;
  }
  plVar5 = (longlong *)FUN_180704f90(param_1 + 0x10,param_2);
  if (plVar5 != (longlong *)**(longlong **)(param_1 + 0x10)) {
    if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
      plVar1 = (longlong *)*plVar5;
      if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
        cVar3 = *(char *)(plVar1[2] + 0x19);
        plVar2 = (longlong *)plVar1[2];
        while (plVar5 = plVar1, cVar3 == '\0') {
          cVar3 = *(char *)(plVar2[2] + 0x19);
          plVar1 = plVar2;
          plVar2 = (longlong *)plVar2[2];
        }
      }
      else {
        cVar3 = *(char *)(plVar5[1] + 0x19);
        plVar1 = (longlong *)plVar5[1];
        while ((plVar2 = plVar1, cVar3 == '\0' && (plVar5 == (longlong *)*plVar2))) {
          cVar3 = *(char *)(plVar2[1] + 0x19);
          plVar1 = (longlong *)plVar2[1];
          plVar5 = plVar2;
        }
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          plVar5 = plVar2;
        }
      }
    }
    else {
      plVar5 = (longlong *)plVar5[2];
    }
  }
  if (plVar5 == *(longlong **)(param_1 + 0x10)) {
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    FUN_180577f30(&uStack_68,param_2,0,0xffffffffffffffff);
    uStack_48 = *param_3;
    uStack_44 = param_3[1];
    uStack_40 = param_3[2];
    uStack_3c = param_3[3];
    uStack_98 = uRam000000018085cea1;
    FUN_180703580(param_1 + 0x10,auStack_78,0,&uStack_68);
  }
  else {
    cVar3 = FUN_180704ba0(param_1,plVar5 + 4,param_2);
    if (cVar3 != '\0') {
      auStack_88[0] = 0;
      uVar4 = func_0x0001806e5510(&uStack_68,2,&UNK_18076b9f0,0x6d);
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076bad0);
      uVar4 = FUN_1806e5640(uVar4,param_2);
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076bae0);
      uVar4 = FUN_1806e5640(uVar4,plVar5 + 4);
      uVar4 = FUN_1806e5700(uVar4,&UNK_180765bd0);
      func_0x0001806e5630(auStack_88,uVar4);
      FUN_1806e55d0(&uStack_68);
      goto code_r0x000180704680;
    }
    if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
      plVar1 = (longlong *)plVar5[2];
      if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
        cVar3 = *(char *)(*plVar1 + 0x19);
        plVar5 = plVar1;
        plVar1 = (longlong *)*plVar1;
        while (cVar3 == '\0') {
          cVar3 = *(char *)(*plVar1 + 0x19);
          plVar5 = plVar1;
          plVar1 = (longlong *)*plVar1;
        }
      }
      else {
        cVar3 = *(char *)(plVar5[1] + 0x19);
        plVar2 = (longlong *)plVar5[1];
        plVar1 = plVar5;
        while ((plVar5 = plVar2, cVar3 == '\0' && (plVar1 == (longlong *)plVar5[2]))) {
          cVar3 = *(char *)(plVar5[1] + 0x19);
          plVar2 = (longlong *)plVar5[1];
          plVar1 = plVar5;
        }
      }
    }
    if ((plVar5 != *(longlong **)(param_1 + 0x10)) &&
       (cVar3 = FUN_180704ba0(param_1,param_2,plVar5 + 4), cVar3 != '\0')) {
      auStack_88[0] = 0;
      uVar4 = func_0x0001806e5510(&uStack_68,2,&UNK_18076b9f0,0x7a);
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076bad0);
      uVar4 = FUN_1806e5640(uVar4,param_2);
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076bae0);
      uVar4 = FUN_1806e5640(uVar4,plVar5 + 4);
      uVar4 = FUN_1806e5700(uVar4,&UNK_180765bd0);
      func_0x0001806e5630(auStack_88,uVar4);
      FUN_1806e55d0(&uStack_68);
      goto code_r0x000180704680;
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    FUN_180577f30(&uStack_68,param_2,0,0xffffffffffffffff);
    uStack_48 = *param_3;
    uStack_44 = param_3[1];
    uStack_40 = param_3[2];
    uStack_3c = param_3[3];
    uStack_98 = uRam000000018085cea1;
    FUN_180702d00(param_1 + 0x10,auStack_78,plVar5,&uStack_68);
  }
  if (0xf < uStack_50) {
    func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
  }
code_r0x000180704680:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

