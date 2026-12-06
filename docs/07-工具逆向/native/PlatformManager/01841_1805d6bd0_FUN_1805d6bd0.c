
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d6bd0(undefined8 param_1,char *param_2,longlong param_3)

{
  char *pcVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  char *pcVar6;
  longlong lVar7;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 uStack_68;
  char cStack_60;
  undefined7 uStack_5f;
  longlong lStack_50;
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_78 = 0x501;
      FUN_18057a4b0(uVar4,4,&UNK_1807d5cf8,&UNK_1807d5d28);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(0);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_78 = 0x504;
      FUN_18057a4b0(uVar4,0,&UNK_1807d5cd0,&UNK_1807d5d28);
    }
    uStack_48 = 0xf;
    lStack_50 = 0;
    cStack_60 = '\0';
    if (*param_2 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_2[lVar7] != '\0');
    }
    FUN_180577de0(&cStack_60,param_2);
    if (lStack_50 != 0) {
      pcVar6 = &cStack_60;
      if (0xf < uStack_48) {
        pcVar6 = (char *)CONCAT71(uStack_5f,cStack_60);
      }
      pcVar6 = pcVar6 + lStack_50;
      pcVar1 = &cStack_60;
      if (0xf < uStack_48) {
        pcVar1 = (char *)CONCAT71(uStack_5f,cStack_60);
      }
      for (; pcVar1 < pcVar6; pcVar1 = pcVar1 + 1) {
        lVar7 = memchr(&UNK_1807cd240,(int)*pcVar1,3);
        if (lVar7 != 0) {
          pcVar6 = &cStack_60;
          if (0xf < uStack_48) {
            pcVar6 = (char *)CONCAT71(uStack_5f,cStack_60);
          }
          lVar7 = (longlong)pcVar1 - (longlong)pcVar6;
          goto code_r0x0001805d6cef;
        }
      }
    }
    lVar7 = -1;
code_r0x0001805d6cef:
    puVar5 = (undefined8 *)FUN_1805815f0(&cStack_60,auStack_40,0,lVar7);
    if (0xf < (ulonglong)puVar5[3]) {
      puVar5 = (undefined8 *)*puVar5;
    }
    atoi(puVar5);
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(auStack_40[0]);
    }
    iVar3 = FUN_1805e2910(param_1);
    if (iVar3 == 0) {
      FUN_1805d69d0(param_1,&cStack_60,1);
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,cStack_60));
    }
    cVar2 = FUN_18057a5b0(0);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_78 = 0x51a;
      FUN_18057a4b0(uVar4,0,&UNK_1807d5ca8,&UNK_1807d5d28);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
  return;
}

