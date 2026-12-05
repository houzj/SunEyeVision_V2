
ulonglong FUN_1801c11f0(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  ulonglong *puVar2;
  byte bVar3;
  byte *pbVar4;
  int *piVar5;
  undefined4 uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  char *pcVar9;
  undefined8 uVar10;
  uint uVar11;
  int iVar12;
  
LAB_1801c1220:
  pbVar4 = (byte *)*param_2;
  uVar7 = 0;
  if (pbVar4 < (byte *)param_2[1]) {
    bVar3 = *pbVar4;
    uVar7 = (ulonglong)bVar3;
    uVar11 = (uint)bVar3;
    if ((char)bVar3 < '\x01') {
      if (((byte *)param_2[1] <= pbVar4 + 1) || (bVar3 = pbVar4[1], (~(uint)bVar3 & uVar11) < 0x80))
      goto LAB_1801c126f;
      uVar11 = (uVar11 - 0x80) + (uint)bVar3 * 0x80;
      uVar7 = (ulonglong)uVar11;
      *param_2 = (longlong)(pbVar4 + 2);
      *(uint *)(param_2 + 4) = uVar11;
    }
    else {
      *(uint *)(param_2 + 4) = uVar11;
      *param_2 = (longlong)(pbVar4 + 1);
    }
LAB_1801c1290:
    iVar12 = (int)uVar7;
    pcVar9 = (char *)(uVar7 >> 3);
    uVar11 = (uint)pcVar9;
    if (uVar11 < 1000) {
      if (uVar11 == 999) {
        if (iVar12 == 0x1f3a) {
LAB_1801c1776:
          plVar1 = param_2 + 7;
          *(int *)plVar1 = (int)*plVar1 + -1;
          if (-1 < (int)*plVar1) {
            do {
              piVar5 = *(int **)(param_1 + 0x70);
              if (piVar5 == (int *)0x0) {
LAB_1801c17a7:
                FUN_1801a3ee0(param_1 + 0x60,*(int *)(param_1 + 0x6c) + 1);
LAB_1801c17b6:
                **(int **)(param_1 + 0x70) = **(int **)(param_1 + 0x70) + 1;
                uVar10 = FUN_1801c4590(0,*(undefined8 *)(param_1 + 0x60));
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0x70) + 8 + (longlong)*(int *)(param_1 + 0x68) * 8) =
                     uVar10;
                *(int *)(param_1 + 0x68) = *(int *)(param_1 + 0x68) + 1;
              }
              else {
                iVar12 = *(int *)(param_1 + 0x68);
                if (*piVar5 <= iVar12) {
                  if (*piVar5 == *(int *)(param_1 + 0x6c)) goto LAB_1801c17a7;
                  goto LAB_1801c17b6;
                }
                uVar10 = *(undefined8 *)(piVar5 + (longlong)iVar12 * 2 + 2);
                *(int *)(param_1 + 0x68) = iVar12 + 1;
              }
              uVar6 = FUN_1801a61f0(param_2);
              pcVar9 = (char *)FUN_1801c3450(uVar10,param_2);
              if (((char)pcVar9 == '\0') ||
                 (pcVar9 = (char *)FUN_1801a5d10(param_2,uVar6), (char)pcVar9 == '\0')) break;
              if (((int)param_2[1] - (int)*param_2 < 2) ||
                 ((pcVar9 = (char *)*param_2, *pcVar9 != -0x46 || (pcVar9[1] != '>'))))
              goto LAB_1801c182e;
              *param_2 = (longlong)(pcVar9 + 2);
            } while( true );
          }
          goto LAB_1801c18c3;
        }
      }
      else {
        pcVar9 = (char *)0x0;
        switch(uVar11 - 1) {
        case 0:
          if (iVar12 == 10) {
            uVar10 = FUN_1801c70c0(param_1);
            pcVar9 = (char *)FUN_18019dfe0(param_2,uVar10);
            if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
            pcVar9 = (char *)*param_2;
            if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'B')) {
              *param_2 = (longlong)(pcVar9 + 1);
LAB_1801c1314:
              uVar10 = FUN_1801c7090(param_1);
              pcVar9 = (char *)FUN_18019dfe0(param_2,uVar10);
              if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
              pcVar9 = (char *)*param_2;
              if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'H')) {
                *param_2 = (longlong)(pcVar9 + 1);
LAB_1801c1356:
                pbVar4 = (byte *)*param_2;
                pcVar9 = (char *)0x0;
                if ((pbVar4 < (byte *)param_2[1]) &&
                   (pcVar9 = (char *)(ulonglong)*pbVar4, *pbVar4 < 0x80)) {
                  *param_2 = (longlong)(pbVar4 + 1);
                }
                else {
                  pcVar9 = (char *)FUN_1801a6560(param_2,pcVar9);
                  if ((longlong)pcVar9 < 0) goto LAB_1801c18c3;
                }
                iVar12 = (int)pcVar9;
                if (iVar12 - 1U < 3) {
                  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x20;
                  *(int *)(param_1 + 0x44) = iVar12;
                }
                else {
                  if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
                    uVar7 = FUN_180001be0();
                  }
                  else {
                    uVar7 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
                  }
                  FUN_1801a5010(uVar7,9,(longlong)iVar12);
                }
                pcVar9 = (char *)*param_2;
                if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'P')) {
                  *param_2 = (longlong)(pcVar9 + 1);
LAB_1801c13ed:
                  pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x40);
                  if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
                  pcVar9 = (char *)*param_2;
                  if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'Z')) {
                    *param_2 = (longlong)(pcVar9 + 1);
LAB_1801c142d:
                    uVar10 = FUN_1801c7060(param_1);
                    pcVar9 = (char *)FUN_18019dfe0(param_2,uVar10);
                    if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                    if (((1 < (int)param_2[1] - (int)*param_2) &&
                        (pcVar9 = (char *)*param_2, *pcVar9 == -0x80)) && (pcVar9[1] == '\x01')) {
                      *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c1481:
                      pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x43);
                      if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x80;
                      if (((1 < (int)param_2[1] - (int)*param_2) &&
                          (pcVar9 = (char *)*param_2, *pcVar9 == -0x78)) && (pcVar9[1] == '\x01')) {
                        *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c14d6:
                        pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x78);
                        if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                        *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x100;
                        if (((1 < (int)param_2[1] - (int)*param_2) &&
                            (pcVar9 = (char *)*param_2, *pcVar9 == -0x70)) && (pcVar9[1] == '\x01'))
                        {
                          *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c152b:
                          pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x79);
                          if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                          *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x200;
                          if (((1 < (int)param_2[1] - (int)*param_2) &&
                              (pcVar9 = (char *)*param_2, *pcVar9 == -0x60)) &&
                             (pcVar9[1] == '\x01')) {
                            *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c1580:
                            pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x41);
                            if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                            *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
                            if (((1 < (int)param_2[1] - (int)*param_2) &&
                                (pcVar9 = (char *)*param_2, *pcVar9 == -0x48)) &&
                               (pcVar9[1] == '\x01')) {
                              *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c15d2:
                              pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x7a);
                              if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x400;
                              if (((1 < (int)param_2[1] - (int)*param_2) &&
                                  (pcVar9 = (char *)*param_2, *pcVar9 == -0x28)) &&
                                 (pcVar9[1] == '\x01')) {
                                *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c1627:
                                pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x42);
                                if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                                *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x10;
                                if (((1 < (int)param_2[1] - (int)*param_2) &&
                                    (pcVar9 = (char *)*param_2, *pcVar9 == -8)) &&
                                   (pcVar9[1] == '\x01')) {
                                  *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c1679:
                                  pcVar9 = (char *)FUN_18019f5e0(param_2,param_1 + 0x7b);
                                  if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                                  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x800;
                                  if (((1 < (int)param_2[1] - (int)*param_2) &&
                                      (pcVar9 = (char *)*param_2, *pcVar9 == -0x5e)) &&
                                     (pcVar9[1] == '\x02')) {
                                    *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c16ce:
                                    uVar10 = FUN_1801c70f0(param_1);
                                    pcVar9 = (char *)FUN_18019dfe0(param_2,uVar10);
                                    if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                                    if (((1 < (int)param_2[1] - (int)*param_2) &&
                                        (pcVar9 = (char *)*param_2, *pcVar9 == -0x56)) &&
                                       (pcVar9[1] == '\x02')) {
                                      *param_2 = (longlong)(pcVar9 + 2);
LAB_1801c1722:
                                      uVar10 = FUN_1801c7030(param_1);
                                      pcVar9 = (char *)FUN_18019dfe0(param_2,uVar10);
                                      if ((char)pcVar9 == '\0') goto LAB_1801c18c3;
                                      if (((1 < (int)param_2[1] - (int)*param_2) &&
                                          (pcVar9 = (char *)*param_2, *pcVar9 == -0x46)) &&
                                         (pcVar9[1] == '>')) {
                                        pcVar9 = pcVar9 + 2;
                                        *param_2 = (longlong)pcVar9;
                                        goto LAB_1801c1776;
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            goto LAB_1801c1220;
          }
          break;
        case 7:
          if (iVar12 == 0x42) goto LAB_1801c1314;
          break;
        case 8:
          if (iVar12 == 0x48) goto LAB_1801c1356;
          break;
        case 9:
          if (iVar12 == 0x50) goto LAB_1801c13ed;
          break;
        case 10:
          if (iVar12 == 0x5a) goto LAB_1801c142d;
          break;
        case 0xf:
          if (iVar12 == 0x80) goto LAB_1801c1481;
          break;
        case 0x10:
          if (iVar12 == 0x88) goto LAB_1801c14d6;
          break;
        case 0x11:
          if (iVar12 == 0x90) goto LAB_1801c152b;
          break;
        case 0x13:
          if (iVar12 == 0xa0) goto LAB_1801c1580;
          break;
        case 0x16:
          if (iVar12 == 0xb8) goto LAB_1801c15d2;
          break;
        case 0x1a:
          if (iVar12 == 0xd8) goto LAB_1801c1627;
          break;
        case 0x1e:
          if (iVar12 == 0xf8) goto LAB_1801c1679;
          break;
        case 0x23:
          if (iVar12 == 0x122) goto LAB_1801c16ce;
          break;
        case 0x24:
          if (iVar12 == 0x12a) goto LAB_1801c1722;
        }
      }
    }
  }
  else {
LAB_1801c126f:
    uVar11 = FUN_1801a6440(param_2,uVar7);
    uVar7 = (ulonglong)uVar11;
    *(uint *)(param_2 + 4) = uVar11;
    uVar11 = uVar11 - 1;
    pcVar9 = (char *)(ulonglong)CONCAT31((int3)(uVar11 >> 8),uVar11 < 0x3fff);
    if (uVar11 < 0x3fff) goto LAB_1801c1290;
  }
  if (((uint)uVar7 == 0) || (pcVar9 = (char *)(uVar7 & 0xffffffffffffff07), (char)pcVar9 == '\x04'))
  goto LAB_1801c185b;
  puVar2 = (ulonglong *)(param_1 + 0x20);
  if ((uint)uVar7 < 8000) {
    if ((*(byte *)puVar2 & 1) == 0) {
      uVar10 = FUN_180001be0();
      pcVar9 = (char *)FUN_1801a2980(param_2,uVar7,uVar10);
    }
    else {
      pcVar9 = (char *)FUN_1801a2980(param_2,uVar7,*puVar2 & 0xfffffffffffffffe);
    }
  }
  else {
    if ((*(byte *)puVar2 & 1) == 0) {
      uVar8 = FUN_180001be0();
    }
    else {
      uVar8 = *puVar2 & 0xfffffffffffffffe;
    }
    pcVar9 = (char *)FUN_1801db6b0(param_1 + 8,uVar7,param_2,DAT_1802b16a8,uVar8);
  }
  if ((char)pcVar9 == '\0') {
LAB_1801c18c3:
    return (ulonglong)pcVar9 & 0xffffffffffffff00;
  }
  goto LAB_1801c1220;
LAB_1801c182e:
  pcVar9 = (char *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((char *)*param_2 == pcVar9) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pcVar9 = (char *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c185b:
    return CONCAT71((int7)((ulonglong)pcVar9 >> 8),1);
  }
  goto LAB_1801c1220;
}

