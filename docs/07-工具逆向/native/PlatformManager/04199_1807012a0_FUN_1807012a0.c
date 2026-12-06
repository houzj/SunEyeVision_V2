
char * FUN_1807012a0(ulonglong param_1,char *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 auVar1 [16];
  undefined1 *puVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  uint uVar6;
  char *pcVar7;
  
  uVar6 = (uint)param_1;
  if ((param_1 & 0xffffffff) != param_1) {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_1;
    lVar4 = SUB168(ZEXT816(0x12e0be826d694b2f) * auVar1,8);
    uVar5 = (param_1 - lVar4 >> 1) + lVar4 >> 0x1d;
    puVar2 = (undefined1 *)FUN_1807012a0(uVar5,param_2,param_2,param_4,0);
    uVar6 = uVar6 + (int)uVar5 * -1000000000;
    uVar5 = (ulonglong)uVar6 / 10000000;
    lVar4 = uVar5 * 2;
    *puVar2 = (&UNK_18076b130)[lVar4];
    puVar2[1] = (&UNK_18076b131)[lVar4];
    uVar6 = uVar6 + (int)uVar5 * -10000000;
    lVar4 = (ulonglong)(uVar6 / 100000) * 2;
    puVar2[2] = (&UNK_18076b130)[lVar4];
    puVar2[3] = (&UNK_18076b131)[lVar4];
    uVar6 = uVar6 % 100000;
    uVar5 = (ulonglong)uVar6 / 1000;
    lVar4 = uVar5 * 2;
    puVar2[4] = (&UNK_18076b130)[lVar4];
    puVar2[5] = (&UNK_18076b131)[lVar4];
    uVar6 = uVar6 + (int)uVar5 * -1000;
    uVar5 = (ulonglong)uVar6 / 10;
    lVar4 = uVar5 * 2;
    puVar2[6] = (&UNK_18076b130)[lVar4];
    puVar2[7] = (&UNK_18076b131)[lVar4];
    puVar2[8] = (char)uVar6 + (char)uVar5 * -10 + '0';
    puVar2[9] = 0;
    return puVar2 + 9;
  }
  uVar5 = param_1 & 0xffffffff;
  if (uVar6 < 1000000000) {
    if (uVar6 < 100) {
      if (uVar6 < 10) {
        *param_2 = (char)uVar5 + '0';
        param_2[1] = '\0';
        return param_2 + 1;
      }
      goto code_r0x00018070127b;
    }
    if (9999 < uVar6) {
      if (999999 < uVar6) {
        if (99999999 < uVar6) {
          iVar3 = (int)(uVar5 / 100000000);
          pcVar7 = param_2 + 1;
          *param_2 = (char)(uVar5 / 100000000) + '0';
          goto code_r0x0001807011f4;
        }
        if (9999999 < uVar6) goto code_r0x0001807011fd;
        iVar3 = (int)(uVar5 / 1000000);
        pcVar7 = param_2 + 1;
        *param_2 = (char)(uVar5 / 1000000) + '0';
        goto code_r0x00018070121f;
      }
      if (99999 < uVar6) goto code_r0x000180701228;
      uVar5 = (param_1 & 0xffffffff) / 10000;
      iVar3 = (int)uVar5;
      pcVar7 = param_2 + 1;
      *param_2 = (char)uVar5 + '0';
      goto code_r0x00018070124a;
    }
    if (999 < uVar6) goto code_r0x000180701253;
    uVar5 = (param_1 & 0xffffffff) / 100;
    iVar3 = (int)uVar5;
    pcVar7 = param_2 + 1;
    *param_2 = (char)uVar5 + '0';
  }
  else {
    iVar3 = (int)(uVar5 / 100000000);
    pcVar7 = param_2 + 2;
    lVar4 = (uVar5 / 100000000) * 2;
    *param_2 = (&UNK_18076b130)[lVar4];
    param_2[1] = (&UNK_18076b131)[lVar4];
code_r0x0001807011f4:
    uVar5 = (ulonglong)(uVar6 + iVar3 * -100000000);
    param_2 = pcVar7;
code_r0x0001807011fd:
    uVar6 = (uint)uVar5;
    iVar3 = (int)(uVar5 / 1000000);
    pcVar7 = param_2 + 2;
    lVar4 = (uVar5 / 1000000) * 2;
    *param_2 = (&UNK_18076b130)[lVar4];
    param_2[1] = (&UNK_18076b131)[lVar4];
code_r0x00018070121f:
    uVar5 = (ulonglong)(uVar6 + iVar3 * -1000000);
    param_2 = pcVar7;
code_r0x000180701228:
    uVar6 = (uint)uVar5;
    iVar3 = (int)(uVar5 / 10000);
    pcVar7 = param_2 + 2;
    lVar4 = (uVar5 / 10000) * 2;
    *param_2 = (&UNK_18076b130)[lVar4];
    param_2[1] = (&UNK_18076b131)[lVar4];
code_r0x00018070124a:
    uVar5 = (ulonglong)(uVar6 + iVar3 * -10000);
    param_2 = pcVar7;
code_r0x000180701253:
    uVar6 = (uint)uVar5;
    iVar3 = (int)(uVar5 / 100);
    pcVar7 = param_2 + 2;
    lVar4 = (uVar5 / 100) * 2;
    *param_2 = (&UNK_18076b130)[lVar4];
    param_2[1] = (&UNK_18076b131)[lVar4];
  }
  uVar6 = uVar6 + iVar3 * -100;
  param_2 = pcVar7;
code_r0x00018070127b:
  *param_2 = (&UNK_18076b130)[(longlong)(int)uVar6 * 2];
  param_2[1] = (&UNK_18076b131)[(longlong)(int)uVar6 * 2];
  param_2[2] = '\0';
  return param_2 + 2;
}

