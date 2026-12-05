
void FUN_1805fc700(longlong param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  char *pcVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined1 *puVar5;
  byte bVar6;
  char cVar7;
  int iVar8;
  int iVar9;
  undefined1 uVar10;
  longlong lVar11;
  longlong lVar12;
  uint uVar13;
  longlong lStack_38;
  uint uStack_30;
  
  plVar1 = (longlong *)*param_2;
  if (*plVar1 != plVar1[2]) {
    *plVar1 = *plVar1 + 1;
  }
  uVar13 = 0;
  lStack_38 = param_1;
  uStack_30 = uVar13;
  lVar12 = param_1;
  do {
    while (bVar6 = func_0x0001805d2dc0(param_2), bVar6 == 0x5c) {
      plVar1 = (longlong *)*param_2;
      lVar11 = *plVar1 - plVar1[1];
      if (*plVar1 != plVar1[2]) {
        *plVar1 = *plVar1 + 1;
      }
      bVar6 = func_0x0001805d2dc0(param_2);
      cVar7 = (&UNK_1807ddbf0)[bVar6];
      if (cVar7 == '\0') {
        if (bVar6 != 0x75) {
          *(undefined4 *)(param_1 + 0x30) = 10;
          *(longlong *)(param_1 + 0x38) = lVar11;
          iVar8 = *(int *)(param_1 + 0x30);
          goto joined_r0x0001805fc937;
        }
        plVar1 = (longlong *)*param_2;
        if (*plVar1 != plVar1[2]) {
          *plVar1 = *plVar1 + 1;
        }
        iVar8 = FUN_1805fdcd0(param_1,param_2,lVar11);
        if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc9d2;
        if (iVar8 - 0xd800U < 0x400) {
          puVar3 = (undefined8 *)*param_2;
          pcVar2 = (char *)*puVar3;
          if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 != '\\')) {
code_r0x0001805fc858:
            *(undefined4 *)(param_1 + 0x30) = 9;
            *(longlong *)(param_1 + 0x38) = lVar11;
            if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc9d2;
          }
          else {
            if (pcVar2 != (char *)puVar3[2]) {
              *puVar3 = pcVar2 + 1;
            }
            puVar3 = (undefined8 *)*param_2;
            pcVar2 = (char *)*puVar3;
            if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 != 'u')) goto code_r0x0001805fc858;
            if (pcVar2 != (char *)puVar3[2]) {
              *puVar3 = pcVar2 + 1;
            }
          }
          iVar9 = FUN_1805fdcd0(param_1,param_2,lVar11);
          if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc9d2;
          if (0x3ff < iVar9 - 0xdc00U) {
            *(undefined4 *)(param_1 + 0x30) = 9;
            *(longlong *)(param_1 + 0x38) = lVar11;
            if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc9d2;
          }
          iVar8 = (iVar9 - 0xdc00U | (iVar8 - 0xd800U) * 0x400) + 0x10000;
        }
        FUN_1805fdd80(&lStack_38,iVar8);
        uVar13 = uStack_30;
        lVar12 = lStack_38;
      }
      else {
        plVar1 = (longlong *)*param_2;
        if (*plVar1 != plVar1[2]) {
          *plVar1 = *plVar1 + 1;
        }
        if (*(longlong *)(lVar12 + 0x20) - *(longlong *)(lVar12 + 0x18) < 1) {
          FUN_1805fbdb0(lVar12,1);
        }
        pcVar2 = *(char **)(lVar12 + 0x18);
        uVar13 = uVar13 + 1;
        *(char **)(lVar12 + 0x18) = pcVar2 + 1;
        *pcVar2 = cVar7;
        uStack_30 = uVar13;
      }
    }
    if (bVar6 == 0x22) {
      plVar1 = (longlong *)*param_2;
      if (*plVar1 != plVar1[2]) {
        *plVar1 = *plVar1 + 1;
      }
      if (*(longlong *)(lVar12 + 0x20) - *(longlong *)(lVar12 + 0x18) < 1) {
        FUN_1805fbdb0(lVar12,1);
      }
      puVar5 = *(undefined1 **)(lVar12 + 0x18);
      uVar13 = uVar13 + 1;
      *(undefined1 **)(lVar12 + 0x18) = puVar5 + 1;
      *puVar5 = 0;
      goto code_r0x0001805fc9d2;
    }
    if (bVar6 < 0x20) {
      plVar1 = (longlong *)*param_2;
      lVar11 = *plVar1;
      if (bVar6 == 0) {
        lVar4 = plVar1[1];
        *(undefined4 *)(param_1 + 0x30) = 0xb;
        *(longlong *)(param_1 + 0x38) = lVar11 - lVar4;
        iVar8 = *(int *)(param_1 + 0x30);
      }
      else {
        lVar4 = plVar1[1];
        *(undefined4 *)(param_1 + 0x30) = 0xc;
        *(longlong *)(param_1 + 0x38) = lVar11 - lVar4;
        iVar8 = *(int *)(param_1 + 0x30);
      }
joined_r0x0001805fc937:
      if (iVar8 != 0) {
code_r0x0001805fc9d2:
        if (*(int *)(param_1 + 0x30) == 0) {
          *(longlong *)(lVar12 + 0x18) = *(longlong *)(lVar12 + 0x18) - (ulonglong)uVar13;
          cVar7 = FUN_1805fd9b0(param_3,*(undefined8 *)(lVar12 + 0x18),uVar13 - 1);
          if (cVar7 == '\0') {
            lVar12 = *(longlong *)*param_2;
            lVar11 = ((longlong *)*param_2)[1];
            *(undefined4 *)(param_1 + 0x30) = 0x10;
            *(longlong *)(param_1 + 0x38) = lVar12 - lVar11;
          }
        }
        return;
      }
    }
    else {
      puVar3 = (undefined8 *)*param_2;
      puVar5 = (undefined1 *)*puVar3;
      if (puVar5 == (undefined1 *)puVar3[2]) {
        uVar10 = 0;
      }
      else {
        uVar10 = *puVar5;
        *puVar3 = puVar5 + 1;
      }
      if (*(longlong *)(lVar12 + 0x20) - *(longlong *)(lVar12 + 0x18) < 1) {
        FUN_1805fbdb0(lVar12,1);
      }
      puVar5 = *(undefined1 **)(lVar12 + 0x18);
      uVar13 = uVar13 + 1;
      *(undefined1 **)(lVar12 + 0x18) = puVar5 + 1;
      *puVar5 = uVar10;
      uStack_30 = uVar13;
    }
  } while( true );
}

