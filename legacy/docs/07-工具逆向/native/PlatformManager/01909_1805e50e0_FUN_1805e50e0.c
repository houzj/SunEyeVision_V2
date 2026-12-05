
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e50e0(undefined8 param_1,undefined8 param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  uint uVar5;
  longlong lVar6;
  undefined1 *puVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined *puVar12;
  undefined8 uVar13;
  undefined1 auStack_198 [32];
  undefined1 *puStack_178;
  float *pfStack_170;
  float **ppfStack_168;
  undefined4 uStack_158;
  undefined4 uStack_154;
  float afStack_150 [2];
  float *pfStack_148;
  undefined8 uStack_140;
  undefined1 uStack_138;
  undefined7 uStack_137;
  ulonglong uStack_128;
  ulonglong uStack_120;
  char acStack_118 [256];
  ulonglong uStack_18;
  longlong lVar7;
  
  uStack_140 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  uVar4 = 0;
  uStack_158 = 0;
  uStack_120 = 0xf;
  uStack_128 = 0;
  uStack_138 = 0;
  uVar13 = FUN_180577de0(&uStack_138,&UNK_1807c90ad,0);
  pfStack_148 = (float *)0x0;
  uStack_154 = 0;
  ppfStack_168 = &pfStack_148;
  pfStack_170 = afStack_150;
  puStack_178 = &uStack_138;
  iVar3 = FUN_1806755b0(uVar13,param_2,&uStack_158,&uStack_154);
  if (iVar3 != 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar13 = FUN_18057a310();
      pfStack_170 = (float *)&UNK_1807d8d20;
      puStack_178 = (undefined1 *)CONCAT44(puStack_178._4_4_,0x153d);
      FUN_18057a4b0(uVar13,4,&UNK_1807cc748,&UNK_1807d8cf0);
    }
    goto code_r0x0001805e53b1;
  }
  acStack_118[0] = '\0';
  func_0x000180746610(acStack_118 + 1,0,0xff);
  uVar1 = uStack_128;
  puVar8 = &uStack_138;
  if (0xf < uStack_120) {
    puVar8 = (undefined1 *)CONCAT71(uStack_137,uStack_138);
  }
  uVar11 = 4;
  if (uStack_128 < 4) {
    uVar11 = uStack_128;
  }
  if (uVar11 != 0) {
    uVar4 = func_0x00018074660a(puVar8,&UNK_1807d8ce4);
  }
  if (uVar4 == 0) {
    if (3 < uVar1) {
      uVar4 = (uint)(uVar1 != 4);
      goto code_r0x0001805e5232;
    }
code_r0x0001805e525b:
    puVar8 = &uStack_138;
    if (0xf < uStack_120) {
      puVar8 = (undefined1 *)CONCAT71(uStack_137,uStack_138);
    }
    uVar11 = 4;
    if (uVar1 < 4) {
      uVar11 = uVar1;
    }
    uVar5 = 0;
    uVar4 = uVar5;
    if (uVar11 != 0) {
      uVar4 = func_0x00018074660a(puVar8,&UNK_1807d8d70);
    }
    if (uVar4 == 0) {
      if (3 < uVar1) {
        uVar4 = (uint)(uVar1 != 4);
        goto code_r0x0001805e529c;
      }
code_r0x0001805e52ce:
      puVar8 = &uStack_138;
      if (0xf < uStack_120) {
        puVar8 = (undefined1 *)CONCAT71(uStack_137,uStack_138);
      }
      uVar11 = 4;
      if (uVar1 < 4) {
        uVar11 = uVar1;
      }
      if (uVar11 != 0) {
        uVar5 = func_0x00018074660a(puVar8,&UNK_1807d8d68,uVar11);
      }
      if (uVar5 == 0) {
        if (uVar1 < 4) goto code_r0x0001805e534a;
        uVar5 = (uint)(uVar1 != 4);
      }
      if (uVar5 == 0) {
        ppfStack_168 = (float **)CONCAT44(ppfStack_168._4_4_,uStack_154);
        pfStack_170 = pfStack_148;
        uVar13 = 0x7da;
        puVar12 = &UNK_1807d8d58;
        goto code_r0x0001805e5333;
      }
    }
    else {
code_r0x0001805e529c:
      if (uVar4 != 0) goto code_r0x0001805e52ce;
      pfStack_170 = (float *)CONCAT44(pfStack_170._4_4_,1);
      puStack_178 = (undefined1 *)CONCAT44(puStack_178._4_4_,uStack_158);
      _snprintf(acStack_118,0xff,&UNK_1807cea40,0x7d3);
    }
  }
  else {
code_r0x0001805e5232:
    if (uVar4 != 0) goto code_r0x0001805e525b;
    ppfStack_168 = (float **)(double)afStack_150[0];
    pfStack_170 = (float *)((ulonglong)pfStack_170 & 0xffffffff00000000);
    uVar13 = 0x7d3;
    puVar12 = &UNK_1807d8d78;
code_r0x0001805e5333:
    puStack_178 = (undefined1 *)CONCAT44(puStack_178._4_4_,uStack_158);
    _snprintf(acStack_118,0xff,puVar12,uVar13);
  }
code_r0x0001805e534a:
  lVar9 = -1;
  lVar7 = -1;
  do {
    lVar6 = lVar7 + 1;
    lVar10 = lVar7 + 1;
    lVar7 = lVar6;
  } while (acStack_118[lVar10] != '\0');
  if (lVar6 != 0) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    do {
      lVar10 = lVar9 + 1;
      lVar7 = lVar9 + 1;
      lVar9 = lVar10;
    } while (acStack_118[lVar7] != '\0');
    FUN_1806203a0(0x1808f6af0,acStack_118,lVar10,1);
  }
code_r0x0001805e53b1:
  if (0xf < uStack_120) {
    __3_YAXPEAX_Z(CONCAT71(uStack_137,uStack_138));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_198);
  return;
}

