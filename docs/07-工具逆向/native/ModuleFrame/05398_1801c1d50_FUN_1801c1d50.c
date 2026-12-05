
ulonglong FUN_1801c1d50(longlong param_1,longlong *param_2)

{
  ulonglong *puVar1;
  longlong *plVar2;
  byte bVar3;
  int iVar4;
  int *piVar5;
  char *pcVar6;
  undefined4 uVar7;
  ulonglong uVar8;
  byte *pbVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  uint uVar12;
  int iVar13;
  ulonglong local_48;
  char local_40;
  ulonglong local_38;
  char local_30;
  ulonglong local_28;
  char local_20;
  ulonglong local_18;
  char local_10;
  
LAB_1801c1d70:
  pbVar9 = (byte *)*param_2;
  uVar11 = 0;
  if (pbVar9 < (byte *)param_2[1]) {
    bVar3 = *pbVar9;
    uVar11 = (ulonglong)bVar3;
    uVar12 = (uint)bVar3;
    if ((char)bVar3 < '\x01') {
      if (((byte *)param_2[1] <= pbVar9 + 1) || (bVar3 = pbVar9[1], (~(uint)bVar3 & uVar12) < 0x80))
      goto LAB_1801c1dbf;
      pbVar9 = pbVar9 + 2;
      uVar12 = (uVar12 - 0x80) + (uint)bVar3 * 0x80;
      uVar11 = (ulonglong)uVar12;
      *param_2 = (longlong)pbVar9;
      *(uint *)(param_2 + 4) = uVar12;
    }
    else {
      pbVar9 = pbVar9 + 1;
      *(uint *)(param_2 + 4) = uVar12;
      *param_2 = (longlong)pbVar9;
    }
LAB_1801c1ddc:
    iVar13 = (int)uVar11;
    iVar4 = (int)(uVar11 >> 3);
    if (iVar4 == 1) {
      if (iVar13 == 8) {
        pbVar9 = (byte *)*param_2;
        if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
          *param_2 = (longlong)(pbVar9 + 1);
          uVar11 = (ulonglong)bVar3;
        }
        else {
          pbVar9 = (byte *)FUN_1801a6740(param_2,&local_48);
          uVar11 = local_48;
          if (local_40 == '\0') goto LAB_1801c212f;
        }
        *(bool *)(param_1 + 0x48) = uVar11 != 0;
        *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
        pcVar6 = (char *)*param_2;
        if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x10')) {
          *param_2 = (longlong)(pcVar6 + 1);
LAB_1801c1ec5:
          pbVar9 = (byte *)*param_2;
          if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
            *param_2 = (longlong)(pbVar9 + 1);
            uVar11 = (ulonglong)bVar3;
          }
          else {
            pbVar9 = (byte *)FUN_1801a6740(param_2,&local_38);
            uVar11 = local_38;
            if (local_30 == '\0') goto LAB_1801c212f;
          }
          *(bool *)(param_1 + 0x49) = uVar11 != 0;
          *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 2;
          pcVar6 = (char *)*param_2;
          if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x18')) {
            *param_2 = (longlong)(pcVar6 + 1);
LAB_1801c1f29:
            pbVar9 = (byte *)*param_2;
            if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
              *param_2 = (longlong)(pbVar9 + 1);
              uVar11 = (ulonglong)bVar3;
            }
            else {
              pbVar9 = (byte *)FUN_1801a6740(param_2,&local_28);
              uVar11 = local_28;
              if (local_20 == '\0') goto LAB_1801c212f;
            }
            *(bool *)(param_1 + 0x4a) = uVar11 != 0;
            *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
            pcVar6 = (char *)*param_2;
            if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '8')) {
              *param_2 = (longlong)(pcVar6 + 1);
LAB_1801c1f8d:
              pbVar9 = (byte *)*param_2;
              if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
                *param_2 = (longlong)(pbVar9 + 1);
                uVar11 = (ulonglong)bVar3;
              }
              else {
                pbVar9 = (byte *)FUN_1801a6740(param_2,&local_18);
                uVar11 = local_18;
                if (local_10 == '\0') goto LAB_1801c212f;
              }
              *(bool *)(param_1 + 0x4b) = uVar11 != 0;
              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
              if (((1 < (int)param_2[1] - (int)*param_2) &&
                  (pcVar6 = (char *)*param_2, *pcVar6 == -0x46)) && (pcVar6[1] == '>')) {
                pbVar9 = (byte *)(pcVar6 + 2);
                *param_2 = (longlong)pbVar9;
LAB_1801c2000:
                plVar2 = param_2 + 7;
                *(int *)plVar2 = (int)*plVar2 + -1;
                if (-1 < (int)*plVar2) {
                  do {
                    piVar5 = *(int **)(param_1 + 0x40);
                    if (piVar5 == (int *)0x0) {
LAB_1801c2037:
                      FUN_1801a3ee0(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
LAB_1801c2046:
                      **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
                      uVar10 = FUN_1801c4590(0,*(undefined8 *)(param_1 + 0x30));
                      *(undefined8 *)
                       (*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8)
                           = uVar10;
                      *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
                    }
                    else {
                      iVar4 = *(int *)(param_1 + 0x38);
                      if (*piVar5 <= iVar4) {
                        if (*piVar5 == *(int *)(param_1 + 0x3c)) goto LAB_1801c2037;
                        goto LAB_1801c2046;
                      }
                      uVar10 = *(undefined8 *)(piVar5 + (longlong)iVar4 * 2 + 2);
                      *(int *)(param_1 + 0x38) = iVar4 + 1;
                    }
                    uVar7 = FUN_1801a61f0(param_2);
                    pbVar9 = (byte *)FUN_1801c3450(uVar10,param_2);
                    if (((char)pbVar9 == '\0') ||
                       (pbVar9 = (byte *)FUN_1801a5d10(param_2,uVar7), (char)pbVar9 == '\0')) break;
                    if (((int)param_2[1] - (int)*param_2 < 2) ||
                       ((pcVar6 = (char *)*param_2, *pcVar6 != -0x46 || (pcVar6[1] != '>'))))
                    goto LAB_1801c20be;
                    *param_2 = (longlong)(pcVar6 + 2);
                  } while( true );
                }
                goto LAB_1801c212f;
              }
            }
          }
        }
        goto LAB_1801c1d70;
      }
    }
    else if (iVar4 == 2) {
      if (iVar13 == 0x10) goto LAB_1801c1ec5;
    }
    else {
      if (iVar4 == 3) {
        if (iVar13 != 0x18) goto LAB_1801c1e06;
        goto LAB_1801c1f29;
      }
      if (iVar4 == 7) {
        if (iVar13 == 0x38) goto LAB_1801c1f8d;
      }
      else if ((iVar4 == 999) && (iVar13 == 0x1f3a)) goto LAB_1801c2000;
    }
  }
  else {
LAB_1801c1dbf:
    uVar12 = FUN_1801a6440(param_2,uVar11);
    uVar11 = (ulonglong)uVar12;
    *(uint *)(param_2 + 4) = uVar12;
    uVar12 = uVar12 - 1;
    pbVar9 = (byte *)(ulonglong)CONCAT31((int3)(uVar12 >> 8),uVar12 < 0x3fff);
    if (uVar12 < 0x3fff) goto LAB_1801c1ddc;
  }
LAB_1801c1e06:
  if (((uint)uVar11 == 0) ||
     (pbVar9 = (byte *)(uVar11 & 0xffffffffffffff07), (char)pbVar9 == '\x04')) goto LAB_1801c20eb;
  puVar1 = (ulonglong *)(param_1 + 0x20);
  if ((uint)uVar11 < 8000) {
    if ((*(byte *)puVar1 & 1) == 0) {
      uVar10 = FUN_180001be0();
      pbVar9 = (byte *)FUN_1801a2980(param_2,uVar11,uVar10);
    }
    else {
      pbVar9 = (byte *)FUN_1801a2980(param_2,uVar11,*puVar1 & 0xfffffffffffffffe);
    }
  }
  else {
    if ((*(byte *)puVar1 & 1) == 0) {
      uVar8 = FUN_180001be0();
    }
    else {
      uVar8 = *puVar1 & 0xfffffffffffffffe;
    }
    pbVar9 = (byte *)FUN_1801db6b0(param_1 + 8,uVar11,param_2,DAT_1802b16c8,uVar8);
  }
  if ((char)pbVar9 == '\0') {
LAB_1801c212f:
    return (ulonglong)pbVar9 & 0xffffffffffffff00;
  }
  goto LAB_1801c1d70;
LAB_1801c20be:
  pbVar9 = (byte *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((byte *)*param_2 == pbVar9) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar9 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c20eb:
    return CONCAT71((int7)((ulonglong)pbVar9 >> 8),1);
  }
  goto LAB_1801c1d70;
}

