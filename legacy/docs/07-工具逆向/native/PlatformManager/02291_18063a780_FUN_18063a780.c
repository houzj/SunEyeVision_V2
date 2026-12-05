
void FUN_18063a780(longlong *param_1,ulonglong *param_2,ulonglong param_3,longlong param_4,
                  int *param_5,int *param_6)

{
  char *pcVar1;
  byte bVar2;
  char cVar3;
  int iVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  uint uVar10;
  uint uVar11;
  int iVar12;
  ulonglong uVar13;
  
  uVar9 = *param_2;
  cVar3 = (char)(int)param_2[1];
  bVar2 = -cVar3;
  iVar12 = 1;
  uVar6 = uVar9 - *param_1;
  uVar13 = 1L << (-cVar3 & 0x3fU);
  uVar8 = uVar9 >> (bVar2 & 0x3f);
  uVar9 = uVar13 - 1 & uVar9;
  uVar7 = (uint)uVar8;
  if (9 < uVar7) {
    if (uVar7 < 100) {
      iVar12 = 2;
    }
    else if (uVar7 < 1000) {
      iVar12 = 3;
    }
    else if (uVar7 < 10000) {
      iVar12 = 4;
    }
    else if (uVar7 < 100000) {
      iVar12 = 5;
    }
    else if (uVar7 < 1000000) {
      iVar12 = 6;
    }
    else if (uVar7 < 10000000) {
      iVar12 = 7;
    }
    else {
      iVar12 = 8;
      if (99999999 < uVar7) {
        iVar12 = 9;
      }
    }
  }
  uVar7 = 0;
  *param_5 = 0;
  do {
    iVar12 = iVar12 + -1;
    uVar11 = (uint)uVar8;
    uVar10 = 0;
    switch(iVar12) {
    case 0:
      uVar8 = 0;
      break;
    case 1:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 10);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -10);
      uVar11 = uVar10;
      break;
    case 2:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 100);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -100);
      uVar11 = uVar10;
      break;
    case 3:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 1000);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -1000);
      uVar11 = uVar10;
      break;
    case 4:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 10000);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -10000);
      uVar11 = uVar10;
      break;
    case 5:
      iVar4 = (int)((uVar8 & 0xffffffff) * 0x4f8b588f >> 0x20);
      uVar10 = (uVar11 - iVar4 >> 1) + iVar4 >> 0x10;
      uVar8 = (ulonglong)(uVar11 + uVar10 * -100000);
      uVar11 = uVar10;
      break;
    case 6:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 1000000);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -1000000);
      uVar11 = uVar10;
      break;
    case 7:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 10000000);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -10000000);
      uVar11 = uVar10;
      break;
    case 8:
      uVar10 = (uint)((uVar8 & 0xffffffff) / 100000000);
      uVar8 = (ulonglong)(uVar11 + uVar10 * -100000000);
      uVar11 = uVar10;
      break;
    default:
      goto code_r0x00018063a95d;
    }
    uVar10 = uVar11;
    if (uVar11 == 0) {
code_r0x00018063a95d:
      uVar11 = uVar10;
      if (*param_5 != 0) goto code_r0x00018063a963;
    }
    else {
code_r0x00018063a963:
      iVar4 = *param_5;
      *(char *)(iVar4 + param_4) = (char)uVar11 + '0';
      *param_5 = iVar4 + 1;
    }
    uVar5 = ((uVar8 & 0xffffffff) << (bVar2 & 0x3f)) + uVar9;
    if (uVar5 <= param_3) {
      *param_6 = *param_6 + iVar12;
      uVar9 = (ulonglong)*(uint *)(&UNK_1807e3968 + (longlong)iVar12 * 4) << (bVar2 & 0x3f);
      if (uVar6 <= uVar5) {
        return;
      }
      iVar12 = *param_5;
      while( true ) {
        if (param_3 - uVar5 < uVar9) {
          return;
        }
        uVar8 = uVar9 + uVar5;
        if ((uVar6 <= uVar8) && (uVar6 - uVar5 <= (uVar9 - uVar6) + uVar5)) break;
        pcVar1 = (char *)((longlong)iVar12 + -1 + param_4);
        *pcVar1 = *pcVar1 + -1;
        uVar5 = uVar8;
        if (uVar6 <= uVar8) {
          return;
        }
      }
      return;
    }
    if (iVar12 < 1) {
      do {
        param_3 = param_3 * 10;
        cVar3 = (char)(uVar9 * 10 >> (bVar2 & 0x3f));
        if ((cVar3 != '\0') || (*param_5 != 0)) {
          iVar4 = *param_5;
          *(char *)(iVar4 + param_4) = cVar3 + '0';
          *param_5 = iVar4 + 1;
        }
        uVar9 = uVar9 * 10 & uVar13 - 1;
        iVar12 = iVar12 + -1;
      } while (param_3 <= uVar9);
      *param_6 = *param_6 + iVar12;
      if (-iVar12 < 9) {
        uVar7 = *(uint *)(&UNK_1807e3968 + (longlong)-iVar12 * 4);
      }
      uVar6 = uVar7 * uVar6;
      if (uVar9 < uVar6) {
        iVar12 = *param_5;
        do {
          if (param_3 - uVar9 < uVar13) {
            return;
          }
          uVar8 = uVar9 + uVar13;
          if ((uVar6 <= uVar8) && (uVar6 - uVar9 <= uVar8 - uVar6)) {
            return;
          }
          pcVar1 = (char *)((longlong)iVar12 + -1 + param_4);
          *pcVar1 = *pcVar1 + -1;
          uVar9 = uVar8;
        } while (uVar8 < uVar6);
      }
      return;
    }
  } while( true );
}

