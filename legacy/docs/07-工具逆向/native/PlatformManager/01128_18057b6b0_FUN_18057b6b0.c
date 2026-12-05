
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057b6b0(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  char cVar1;
  longlong lVar2;
  int iVar3;
  char *pcVar4;
  char *pcVar5;
  longlong lVar6;
  undefined1 auStack_f8 [32];
  char *pcStack_d8;
  int iStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  char *pcStack_b8;
  undefined8 *puStack_b0;
  undefined4 uStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  longlong lStack_88;
  ulonglong uStack_80;
  undefined1 auStack_78 [16];
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined1 auStack_58 [16];
  undefined8 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  uStack_a8 = 0;
  puStack_b0 = param_2;
  if (param_3 == 0) {
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180577de0(param_2,&UNK_1807c90ad);
  }
  else {
    uStack_80 = 0xf;
    lStack_88 = 0;
    uStack_98 = 0;
    FUN_180577de0(&uStack_98,&UNK_1807c90ad,0);
    pcStack_b8 = (char *)0x0;
    uStack_c0 = 0;
    uStack_c8 = 0;
    iStack_d0 = 0;
    pcStack_d8 = (char *)0x0;
    lVar6 = -1;
    iVar3 = WideCharToMultiByte(0xfde9,0,param_3,0xffffffff);
    if (iVar3 == 0) {
      uStack_60 = 0xf;
      uStack_68 = 0;
      auStack_78[0] = 0;
      FUN_180577f30(auStack_78,&uStack_98,0,0xffffffffffffffff);
      func_0x0001807464e2(auStack_78,&UNK_18084e308);
    }
    pcVar4 = (char *)func_0x000180745d3c((longlong)iVar3,0x180878bb9);
    pcVar5 = pcVar4;
    pcStack_b8 = pcVar4;
    if (pcVar4 == (char *)0x0) {
      uStack_40 = 0xf;
      uStack_48 = 0;
      auStack_58[0] = 0;
      FUN_180577f30(auStack_58,&uStack_98,0,0xffffffffffffffff);
      pcVar5 = (char *)func_0x0001807464e2(auStack_58,&UNK_18084e308);
    }
    uStack_c0 = 0;
    uStack_c8 = 0;
    pcStack_d8 = pcVar5;
    iStack_d0 = iVar3;
    WideCharToMultiByte(0xfde9,0,param_3,0xffffffff);
    pcVar4[(longlong)iVar3 + -1] = '\0';
    cVar1 = *pcVar4;
    lVar2 = 0;
    while (cVar1 != '\0') {
      lVar6 = lVar6 + 1;
      lVar2 = lVar6;
      cVar1 = pcVar4[lVar6];
    }
    FUN_180577de0(&uStack_98,pcVar4,lVar2);
    ___V_YAXPEAX_Z(pcVar4);
    pcStack_b8 = (char *)0x0;
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (uStack_80 < 0x10) {
      if (lStack_88 != -1) {
        memmove(param_2,&uStack_98);
      }
    }
    else {
      *param_2 = CONCAT71(uStack_97,uStack_98);
    }
    param_2[2] = lStack_88;
    param_2[3] = uStack_80;
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_f8);
  return;
}

