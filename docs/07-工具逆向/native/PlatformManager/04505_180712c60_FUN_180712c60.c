
ulonglong FUN_180712c60(longlong param_1,longlong *param_2)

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
  
code_r0x000180712c90:
  pbVar4 = (byte *)*param_2;
  uVar7 = 0;
  if (pbVar4 < (byte *)param_2[1]) {
    bVar3 = *pbVar4;
    uVar7 = (ulonglong)bVar3;
    uVar11 = (uint)bVar3;
    if ((char)bVar3 < '\x01') {
      if (((byte *)param_2[1] <= pbVar4 + 1) || (bVar3 = pbVar4[1], (~(uint)bVar3 & uVar11) < 0x80))
      goto code_r0x000180712cdf;
      uVar11 = (uVar11 - 0x80) + (uint)bVar3 * 0x80;
      uVar7 = (ulonglong)uVar11;
      *param_2 = (longlong)(pbVar4 + 2);
      *(uint *)(param_2 + 4) = uVar11;
    }
    else {
      *(uint *)(param_2 + 4) = uVar11;
      *param_2 = (longlong)(pbVar4 + 1);
    }
code_r0x000180712d00:
    iVar12 = (int)uVar7;
    pcVar9 = (char *)(uVar7 >> 3);
    uVar11 = (uint)pcVar9;
    if (uVar11 < 1000) {
      if (uVar11 == 999) {
        if (iVar12 == 0x1f3a) {
code_r0x0001807131e6:
          plVar1 = param_2 + 7;
          *(int *)plVar1 = (int)*plVar1 + -1;
          if (-1 < (int)*plVar1) {
            do {
              piVar5 = *(int **)(param_1 + 0x70);
              if (piVar5 == (int *)0x0) {
code_r0x000180713217:
                func_0x0001806f5760(param_1 + 0x60,*(int *)(param_1 + 0x6c) + 1);
code_r0x000180713226:
                **(int **)(param_1 + 0x70) = **(int **)(param_1 + 0x70) + 1;
                uVar10 = func_0x000180716000(0,*(undefined8 *)(param_1 + 0x60));
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0x70) + 8 + (longlong)*(int *)(param_1 + 0x68) * 8) =
                     uVar10;
                *(int *)(param_1 + 0x68) = *(int *)(param_1 + 0x68) + 1;
              }
              else {
                iVar12 = *(int *)(param_1 + 0x68);
                if (*piVar5 <= iVar12) {
                  if (*piVar5 == *(int *)(param_1 + 0x6c)) goto code_r0x000180713217;
                  goto code_r0x000180713226;
                }
                uVar10 = *(undefined8 *)(piVar5 + (longlong)iVar12 * 2 + 2);
                *(int *)(param_1 + 0x68) = iVar12 + 1;
              }
              uVar6 = FUN_1806f7a80(param_2);
              pcVar9 = (char *)FUN_180714ec0(uVar10,param_2);
              if (((char)pcVar9 == '\0') ||
                 (pcVar9 = (char *)func_0x0001806f75a0(param_2,uVar6), (char)pcVar9 == '\0')) break;
              if (((int)param_2[1] - (int)*param_2 < 2) ||
                 ((pcVar9 = (char *)*param_2, *pcVar9 != -0x46 || (pcVar9[1] != '>'))))
              goto code_r0x00018071329e;
              *param_2 = (longlong)(pcVar9 + 2);
            } while( true );
          }
          goto code_r0x000180713333;
        }
      }
      else {
        pcVar9 = (char *)0x0;
        switch(uVar11 - 1) {
        case 0:
          if (iVar12 == 10) {
            uVar10 = FUN_180718c30(param_1);
            pcVar9 = (char *)FUN_1806ef7b0(param_2,uVar10);
            if ((char)pcVar9 == '\0') goto code_r0x000180713333;
            pcVar9 = (char *)*param_2;
            if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'B')) {
              *param_2 = (longlong)(pcVar9 + 1);
code_r0x000180712d84:
              uVar10 = FUN_180718c00(param_1);
              pcVar9 = (char *)FUN_1806ef7b0(param_2,uVar10);
              if ((char)pcVar9 == '\0') goto code_r0x000180713333;
              pcVar9 = (char *)*param_2;
              if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'H')) {
                *param_2 = (longlong)(pcVar9 + 1);
code_r0x000180712dc6:
                pbVar4 = (byte *)*param_2;
                pcVar9 = (char *)0x0;
                if ((pbVar4 < (byte *)param_2[1]) &&
                   (pcVar9 = (char *)(ulonglong)*pbVar4, *pbVar4 < 0x80)) {
                  *param_2 = (longlong)(pbVar4 + 1);
                }
                else {
                  pcVar9 = (char *)FUN_1806f7de0(param_2,pcVar9);
                  if ((longlong)pcVar9 < 0) goto code_r0x000180713333;
                }
                iVar12 = (int)pcVar9;
                if (iVar12 - 1U < 3) {
                  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x20;
                  *(int *)(param_1 + 0x44) = iVar12;
                }
                else {
                  if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
                    uVar7 = FUN_180571530();
                  }
                  else {
                    uVar7 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
                  }
                  FUN_1806f68c0(uVar7,9,(longlong)iVar12);
                }
                pcVar9 = (char *)*param_2;
                if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'P')) {
                  *param_2 = (longlong)(pcVar9 + 1);
code_r0x000180712e5d:
                  pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x40);
                  if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
                  pcVar9 = (char *)*param_2;
                  if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'Z')) {
                    *param_2 = (longlong)(pcVar9 + 1);
code_r0x000180712e9d:
                    uVar10 = FUN_180718bd0(param_1);
                    pcVar9 = (char *)FUN_1806ef7b0(param_2,uVar10);
                    if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                    if (((1 < (int)param_2[1] - (int)*param_2) &&
                        (pcVar9 = (char *)*param_2, *pcVar9 == -0x80)) && (pcVar9[1] == '\x01')) {
                      *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180712ef1:
                      pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x43);
                      if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x80;
                      if (((1 < (int)param_2[1] - (int)*param_2) &&
                          (pcVar9 = (char *)*param_2, *pcVar9 == -0x78)) && (pcVar9[1] == '\x01')) {
                        *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180712f46:
                        pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x78);
                        if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                        *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x100;
                        if (((1 < (int)param_2[1] - (int)*param_2) &&
                            (pcVar9 = (char *)*param_2, *pcVar9 == -0x70)) && (pcVar9[1] == '\x01'))
                        {
                          *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180712f9b:
                          pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x79);
                          if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                          *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x200;
                          if (((1 < (int)param_2[1] - (int)*param_2) &&
                              (pcVar9 = (char *)*param_2, *pcVar9 == -0x60)) &&
                             (pcVar9[1] == '\x01')) {
                            *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180712ff0:
                            pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x41);
                            if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                            *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
                            if (((1 < (int)param_2[1] - (int)*param_2) &&
                                (pcVar9 = (char *)*param_2, *pcVar9 == -0x48)) &&
                               (pcVar9[1] == '\x01')) {
                              *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180713042:
                              pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x7a);
                              if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x400;
                              if (((1 < (int)param_2[1] - (int)*param_2) &&
                                  (pcVar9 = (char *)*param_2, *pcVar9 == -0x28)) &&
                                 (pcVar9[1] == '\x01')) {
                                *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180713097:
                                pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x42);
                                if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                                *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x10;
                                if (((1 < (int)param_2[1] - (int)*param_2) &&
                                    (pcVar9 = (char *)*param_2, *pcVar9 == -8)) &&
                                   (pcVar9[1] == '\x01')) {
                                  *param_2 = (longlong)(pcVar9 + 2);
code_r0x0001807130e9:
                                  pcVar9 = (char *)FUN_1806f0e50(param_2,param_1 + 0x7b);
                                  if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                                  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x800;
                                  if (((1 < (int)param_2[1] - (int)*param_2) &&
                                      (pcVar9 = (char *)*param_2, *pcVar9 == -0x5e)) &&
                                     (pcVar9[1] == '\x02')) {
                                    *param_2 = (longlong)(pcVar9 + 2);
code_r0x00018071313e:
                                    uVar10 = FUN_180718c60(param_1);
                                    pcVar9 = (char *)FUN_1806ef7b0(param_2,uVar10);
                                    if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                                    if (((1 < (int)param_2[1] - (int)*param_2) &&
                                        (pcVar9 = (char *)*param_2, *pcVar9 == -0x56)) &&
                                       (pcVar9[1] == '\x02')) {
                                      *param_2 = (longlong)(pcVar9 + 2);
code_r0x000180713192:
                                      uVar10 = FUN_180718ba0(param_1);
                                      pcVar9 = (char *)FUN_1806ef7b0(param_2,uVar10);
                                      if ((char)pcVar9 == '\0') goto code_r0x000180713333;
                                      if (((1 < (int)param_2[1] - (int)*param_2) &&
                                          (pcVar9 = (char *)*param_2, *pcVar9 == -0x46)) &&
                                         (pcVar9[1] == '>')) {
                                        pcVar9 = pcVar9 + 2;
                                        *param_2 = (longlong)pcVar9;
                                        goto code_r0x0001807131e6;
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
            goto code_r0x000180712c90;
          }
          break;
        case 7:
          if (iVar12 == 0x42) goto code_r0x000180712d84;
          break;
        case 8:
          if (iVar12 == 0x48) goto code_r0x000180712dc6;
          break;
        case 9:
          if (iVar12 == 0x50) goto code_r0x000180712e5d;
          break;
        case 10:
          if (iVar12 == 0x5a) goto code_r0x000180712e9d;
          break;
        case 0xf:
          if (iVar12 == 0x80) goto code_r0x000180712ef1;
          break;
        case 0x10:
          if (iVar12 == 0x88) goto code_r0x000180712f46;
          break;
        case 0x11:
          if (iVar12 == 0x90) goto code_r0x000180712f9b;
          break;
        case 0x13:
          if (iVar12 == 0xa0) goto code_r0x000180712ff0;
          break;
        case 0x16:
          if (iVar12 == 0xb8) goto code_r0x000180713042;
          break;
        case 0x1a:
          if (iVar12 == 0xd8) goto code_r0x000180713097;
          break;
        case 0x1e:
          if (iVar12 == 0xf8) goto code_r0x0001807130e9;
          break;
        case 0x23:
          if (iVar12 == 0x122) goto code_r0x00018071313e;
          break;
        case 0x24:
          if (iVar12 == 0x12a) goto code_r0x000180713192;
        }
      }
    }
  }
  else {
code_r0x000180712cdf:
    uVar11 = FUN_1806f7cc0(param_2,uVar7);
    uVar7 = (ulonglong)uVar11;
    *(uint *)(param_2 + 4) = uVar11;
    uVar11 = uVar11 - 1;
    pcVar9 = (char *)(ulonglong)CONCAT31((int3)(uVar11 >> 8),uVar11 < 0x3fff);
    if (uVar11 < 0x3fff) goto code_r0x000180712d00;
  }
  if (((uint)uVar7 == 0) || (pcVar9 = (char *)(uVar7 & 0xffffffffffffff07), (char)pcVar9 == '\x04'))
  goto code_r0x0001807132cb;
  puVar2 = (ulonglong *)(param_1 + 0x20);
  if ((uint)uVar7 < 8000) {
    if ((*(byte *)puVar2 & 1) == 0) {
      uVar10 = FUN_180571530();
      pcVar9 = (char *)FUN_1806f41f0(param_2,uVar7,uVar10);
    }
    else {
      pcVar9 = (char *)FUN_1806f41f0(param_2,uVar7,*puVar2 & 0xfffffffffffffffe);
    }
  }
  else {
    if ((*(byte *)puVar2 & 1) == 0) {
      uVar8 = FUN_180571530();
    }
    else {
      uVar8 = *puVar2 & 0xfffffffffffffffe;
    }
    pcVar9 = (char *)FUN_18072d370(param_1 + 8,uVar7,param_2,uRam000000018085cef0,uVar8);
  }
  if ((char)pcVar9 == '\0') {
code_r0x000180713333:
    return (ulonglong)pcVar9 & 0xffffffffffffff00;
  }
  goto code_r0x000180712c90;
code_r0x00018071329e:
  pcVar9 = (char *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((char *)*param_2 == pcVar9) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pcVar9 = (char *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001807132cb:
    return CONCAT71((int7)((ulonglong)pcVar9 >> 8),1);
  }
  goto code_r0x000180712c90;
}

