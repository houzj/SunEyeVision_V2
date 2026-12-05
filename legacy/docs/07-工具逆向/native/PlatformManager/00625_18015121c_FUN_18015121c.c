
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18015121c(longlong param_1,undefined8 param_2,int param_3,undefined4 *param_4)

{
  undefined4 *puVar1;
  undefined1 uVar2;
  undefined4 uVar3;
  uint uVar4;
  uint3 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  byte bVar9;
  byte bVar10;
  longlong lVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  longlong lVar14;
  int iVar15;
  uint uVar16;
  ushort uVar17;
  uint uVar18;
  undefined8 uVar19;
  ulonglong uVar20;
  byte bVar21;
  byte bVar22;
  byte bVar23;
  uint uVar24;
  uint uVar25;
  longlong lStackX_8;
  uint auStackX_10 [2];
  longlong lStackX_20;
  undefined *puStack_40;
  
  puStack_40 = &UNK_18015123e;
  lVar11 = FUN_180746640();
  lVar11 = -lVar11;
  uVar12 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar11);
  uVar2 = *(undefined1 *)(param_1 + 0xe4);
  uVar24 = *(uint *)(param_1 + 0xe0);
  bVar23 = *(byte *)(param_1 + 0xe5);
  bVar21 = *(byte *)(param_1 + 0xe6);
  uVar25 = 0;
  *param_4 = 0;
  *(int *)(&stack0xfffffffffffffffc + lVar11) = (int)CONCAT71((int7)(uVar12 >> 8),uVar2);
  *(undefined8 *)((longlong)&lStackX_8 + lVar11) = param_2;
  *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151294;
  EnterCriticalSection(0x18085de00);
  lVar14 = 0;
  *(longlong *)((longlong)&lStackX_20 + lVar11) = (longlong)param_3;
  *(undefined8 *)(&stack0x00000000 + lVar11) = 0;
  if (0 < param_3) {
    do {
      uVar13 = 0;
      puVar1 = (undefined4 *)(*(longlong *)((longlong)&lStackX_8 + lVar11) + lVar14 * 0x10);
      uVar3 = *puVar1;
      uVar6 = puVar1[1];
      uVar7 = puVar1[2];
      uVar8 = puVar1[3];
      *(undefined4 *)(&stack0xfffffffffffffff8 + lVar11) = 0;
      *(undefined4 *)((longlong)auStackX_10 + lVar11) = uVar3;
      *(undefined4 *)((longlong)auStackX_10 + lVar11 + 4) = uVar6;
      *(undefined4 *)(&stack0x00000018 + lVar11) = uVar7;
      *(undefined4 *)(&stack0x0000001c + lVar11) = uVar8;
      uVar20 = uVar13;
      if (*(int *)((longlong)auStackX_10 + lVar11) != 0) {
        do {
          iVar15 = (int)uVar13;
          uVar16 = *(uint *)(&stack0xfffffffffffffffc + lVar11);
          bVar10 = *(byte *)(uVar20 + *(longlong *)(&stack0x00000018 + lVar11));
          uVar18 = 0xfffd;
          bVar22 = 0;
          if ((char)uVar16 != '\0') {
            uVar5 = (uint3)(uVar16 >> 8);
            if ((bVar10 & 0xc0) == 0x80) {
              uVar16 = CONCAT31(uVar5,(char)uVar16 + -1);
              uVar18 = bVar10 & 0x3f | uVar24 << 6;
code_r0x000180151329:
              iVar15 = *(int *)(&stack0xfffffffffffffff8 + lVar11);
            }
            else {
              iVar15 = iVar15 + -1;
              uVar16 = (uint)uVar5 << 8;
              *(int *)(&stack0xfffffffffffffff8 + lVar11) = iVar15;
              uVar20 = uVar20 - 1;
            }
            *(uint *)(&stack0xfffffffffffffffc + lVar11) = uVar16;
            uVar24 = uVar18;
code_r0x000180151366:
            if ((char)uVar16 == '\0') goto code_r0x00018015136f;
            goto code_r0x000180151aa0;
          }
          bVar9 = ~bVar10;
          uVar4 = 0x1f;
          if (bVar9 != 0) {
            for (; bVar9 >> uVar4 == 0; uVar4 = uVar4 - 1) {
            }
          }
          uVar24 = uVar18;
          if (bVar9 == 0) goto code_r0x000180151366;
          if (uVar4 != 7) {
            if (uVar4 < 6) {
              uVar18 = 0xff >> (8U - (char)uVar4 & 0x1f) & (uint)bVar10;
              uVar16 = (uint)(byte)(6 - (char)uVar4);
              goto code_r0x000180151329;
            }
            goto code_r0x000180151366;
          }
          uVar24 = (uint)bVar10;
code_r0x00018015136f:
          if (bVar21 == 0) {
            if (uVar24 == 0x1b) {
              bVar21 = 2;
            }
            else {
              bVar22 = bVar21;
              if (uVar24 != 0x9b) {
code_r0x0001801519dc:
                if (0xffff < uVar24) {
                  uVar24 = 0xfffd;
                }
                bVar21 = bVar22;
                if ((uVar24 == 10) || (uVar24 == 0xd)) {
                  if ((bVar23 != 0) && (uVar24 != bVar23)) goto code_r0x000180151a3e;
                  if (0x2000 - (ulonglong)uVar25 < 2) {
                    *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151a75;
                    FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                    uVar25 = 0;
                  }
                  *(undefined2 *)(&stack0x00000028 + (ulonglong)uVar25 * 2 + lVar11) = 0xd;
                  bVar23 = (byte)uVar24;
                  *(undefined2 *)(&stack0x00000028 + (ulonglong)(uVar25 + 1) * 2 + lVar11) = 10;
                  uVar25 = uVar25 + 2;
                }
                else if (uVar24 < 0x10000) {
                  if (uVar25 == 0x2000) {
                    *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151a2c;
                    FUN_180150a5c(param_1,&stack0x00000028 + lVar11,0x2000,param_4);
                    uVar25 = 0;
                  }
                  uVar13 = (ulonglong)uVar25;
                  uVar25 = uVar25 + 1;
                  *(short *)(&stack0x00000028 + uVar13 * 2 + lVar11) = (short)uVar24;
code_r0x000180151a3e:
                  bVar23 = 0;
                }
                goto code_r0x000180151a9c;
              }
code_r0x000180151387:
              *(undefined1 *)(param_1 + 0xe7) = 0;
              bVar21 = 4;
            }
          }
          else if (bVar21 == 2) {
            if (uVar24 == 0x1b) goto code_r0x000180151aa0;
            if (uVar24 == 0x37) {
              if (uVar25 != 0) {
                *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151475;
                FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                uVar25 = 0;
              }
              uVar19 = 1;
code_r0x00018015147c:
              *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151487;
              FUN_180151080(param_1,uVar19,param_4);
            }
            else {
              if (uVar24 != 0x38) {
                if (uVar24 == 0x50) {
code_r0x000180151429:
                  bVar21 = 8;
                }
                else {
                  if (uVar24 == 0x5b) goto code_r0x000180151387;
                  if (0x5c < uVar24) {
                    if (uVar24 < 0x60) goto code_r0x000180151429;
                    if (uVar24 == 99) {
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_1801513f8;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151408;
                      FUN_180150b5c(param_1);
                      goto code_r0x00018015140b;
                    }
                  }
                  bVar21 = bVar22;
                  if (0x1f < uVar24 - 0x40) goto code_r0x0001801519dc;
                }
                goto code_r0x000180151aa0;
              }
              if (uVar25 != 0) {
                *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151449;
                FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                uVar25 = 0;
              }
              uVar19 = 1;
code_r0x000180151450:
              *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015145b;
              FUN_180151144(param_1,uVar19,param_4);
            }
code_r0x00018015140b:
            bVar21 = 0;
code_r0x000180151a9c:
            iVar15 = *(int *)(&stack0xfffffffffffffff8 + lVar11);
          }
          else if ((bVar21 & 4) == 0) {
            if ((bVar21 & 8) == 0) {
              *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_1801519d3;
              func_0x0001807466e8();
              bVar22 = bVar21;
              goto code_r0x0001801519dc;
            }
            if ((bVar21 & 0x40) == 0) {
              if ((uVar24 == 7) || ((uVar24 == 0x5c && ((bVar21 & 2) != 0))))
              goto code_r0x00018015194d;
              if (uVar24 == 0x1b) {
                bVar21 = bVar21 | 2;
              }
              else if (uVar24 == 0x22) {
                bVar21 = bVar21 & 0x3d | 0x40;
              }
              else {
                bVar21 = bVar21 & 0xfd;
              }
            }
            else if ((char)bVar21 < '\0') {
              bVar21 = bVar21 & 0x7f;
            }
            else if (uVar24 == 0x22) {
              bVar21 = bVar21 & 0xbf;
            }
            else if (uVar24 == 0x5c) {
              bVar21 = bVar21 | 0x80;
            }
          }
          else if ((bVar21 & 0x10) == 0) {
            if (uVar24 - 0x30 < 10) {
              if ((bVar21 & 0x20) == 0) {
                if (3 < *(byte *)(param_1 + 0xe7)) goto code_r0x0001801514ba;
                bVar21 = bVar21 | 0x20;
                bVar10 = *(byte *)(param_1 + 0xe7) + 1;
                *(byte *)(param_1 + 0xe7) = bVar10;
                *(short *)(param_1 + 0xe6 + (ulonglong)bVar10 * 2) = (short)uVar24 + -0x30;
              }
              else {
                uVar17 = *(ushort *)(param_1 + 0xe6 + (ulonglong)*(byte *)(param_1 + 0xe7) * 2);
                uVar16 = ((uint)uVar17 + (uint)uVar17 * 4) * 2;
                if (uVar16 < 0x10000) {
                  *(short *)(param_1 + 0xe6 + (ulonglong)*(byte *)(param_1 + 0xe7) * 2) =
                       (short)uVar16 + (short)uVar24 + -0x30;
                }
                else {
                  bVar21 = bVar21 | 0x10;
                }
              }
              goto code_r0x000180151a9c;
            }
            if (uVar24 == 0x3b) {
              if ((bVar21 & 0x20) == 0) {
                if (3 < *(byte *)(param_1 + 0xe7)) goto code_r0x0001801514ba;
                bVar10 = *(byte *)(param_1 + 0xe7) + 1;
                *(byte *)(param_1 + 0xe7) = bVar10;
                *(undefined2 *)(param_1 + 0xe6 + (ulonglong)bVar10 * 2) = 0;
              }
              else {
                bVar21 = bVar21 & 0xdf;
              }
            }
            else {
              if ((uVar24 - 0x40 < 0x3f) &&
                 ((*(char *)(param_1 + 0xe7) != '\0' || (uVar24 != 0x5b)))) {
                if (0x48 < uVar24) {
                  if (uVar24 == 0x4a) {
                    if (uVar25 != 0) {
                      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151908;
                      FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                      uVar25 = 0;
                    }
                    uVar17 = 0;
                    if (*(char *)(param_1 + 0xe7) != '\0') {
                      uVar17 = *(ushort *)(param_1 + 0xe8);
                    }
                    if (uVar17 < 3) {
                      uVar19 = 1;
code_r0x00018015192f:
                      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015193a;
                      FUN_180150c78(param_1,uVar17,uVar19,param_4);
                    }
                  }
                  else if (uVar24 == 0x4b) {
                    if (uVar25 != 0) {
                      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_1801518c7;
                      FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                      uVar25 = 0;
                    }
                    uVar17 = 0;
                    if (*(char *)(param_1 + 0xe7) != '\0') {
                      uVar17 = *(ushort *)(param_1 + 0xe8);
                    }
                    if (uVar17 < 3) {
                      uVar19 = 0;
                      goto code_r0x00018015192f;
                    }
                  }
                  else {
                    if (uVar24 == 0x66) goto code_r0x000180151844;
                    if (uVar24 == 0x6d) {
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015182f;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015183f;
                      FUN_180150dec(param_1,param_4);
                    }
                    else {
                      if (uVar24 == 0x73) {
                        if (uVar25 != 0) {
                          *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015180b;
                          FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                          uVar25 = 0;
                        }
                        uVar19 = 0;
                        goto code_r0x00018015147c;
                      }
                      if (uVar24 == 0x75) {
                        if (uVar25 != 0) {
                          *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_1801517e7;
                          FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                          uVar25 = 0;
                        }
                        uVar19 = 0;
                        goto code_r0x000180151450;
                      }
                    }
                  }
                  goto code_r0x00018015140b;
                }
                if (uVar24 == 0x48) {
code_r0x000180151844:
                  if (uVar25 != 0) {
                    *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015185c;
                    FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                    uVar25 = 0;
                  }
                  uVar18 = 0;
                  uVar16 = uVar18;
                  if ((*(byte *)(param_1 + 0xe7) != 0) && (*(ushort *)(param_1 + 0xe8) != 0)) {
                    uVar16 = *(ushort *)(param_1 + 0xe8) - 1;
                  }
                  if ((1 < *(byte *)(param_1 + 0xe7)) && (*(ushort *)(param_1 + 0xea) != 0)) {
                    uVar18 = *(ushort *)(param_1 + 0xea) - 1;
                  }
                  *(undefined4 **)(&stack0xfffffffffffffff0 + lVar11) = param_4;
                  (&stack0xffffffffffffffe8)[lVar11] = 0;
code_r0x00018015160d:
                  uVar19 = 0;
                }
                else {
                  if (uVar24 == 0x41) {
                    if (uVar25 != 0) {
                      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015177b;
                      FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                      uVar25 = 0;
                    }
                    if (*(char *)(param_1 + 0xe7) == '\0') {
                      uVar16 = 1;
                    }
                    else {
                      uVar16 = (uint)*(ushort *)(param_1 + 0xe8);
                    }
                    uVar16 = -uVar16;
code_r0x00018015175b:
                    uVar19 = 1;
                  }
                  else {
                    if (uVar24 == 0x42) {
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_18015173c;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      if (*(char *)(param_1 + 0xe7) == '\0') {
                        uVar16 = 1;
                      }
                      else {
                        uVar16 = (uint)*(ushort *)(param_1 + 0xe8);
                      }
                      goto code_r0x00018015175b;
                    }
                    if (uVar24 == 0x43) {
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151705;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      if (*(char *)(param_1 + 0xe7) == '\0') {
                        uVar18 = 1;
                      }
                      else {
                        uVar18 = (uint)*(ushort *)(param_1 + 0xe8);
                      }
code_r0x0001801516d8:
                      *(undefined4 **)(&stack0xfffffffffffffff0 + lVar11) = param_4;
                      uVar16 = 0;
                      uVar19 = 1;
                      (&stack0xffffffffffffffe8)[lVar11] = 1;
                      goto code_r0x000180151610;
                    }
                    if (uVar24 == 0x44) {
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_1801516b9;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      if (*(char *)(param_1 + 0xe7) == '\0') {
                        uVar18 = 1;
                      }
                      else {
                        uVar18 = (uint)*(ushort *)(param_1 + 0xe8);
                      }
                      uVar18 = -uVar18;
                      goto code_r0x0001801516d8;
                    }
                    if (uVar24 == 0x45) {
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151680;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      if (*(char *)(param_1 + 0xe7) == '\0') {
                        uVar16 = 1;
                      }
                      else {
                        uVar16 = (uint)*(ushort *)(param_1 + 0xe8);
                      }
                    }
                    else {
                      if (uVar24 != 0x46) {
                        if (uVar24 != 0x47) goto code_r0x00018015140b;
                        if (uVar25 != 0) {
                          *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_1801515db;
                          FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                          uVar25 = 0;
                        }
                        uVar18 = 0;
                        if ((*(char *)(param_1 + 0xe7) != '\0') &&
                           (*(ushort *)(param_1 + 0xe8) != 0)) {
                          uVar18 = *(ushort *)(param_1 + 0xe8) - 1;
                        }
                        *(undefined4 **)(&stack0xfffffffffffffff0 + lVar11) = param_4;
                        uVar16 = 0;
                        (&stack0xffffffffffffffe8)[lVar11] = 1;
                        goto code_r0x00018015160d;
                      }
                      if (uVar25 != 0) {
                        *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151635;
                        FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
                        uVar25 = 0;
                      }
                      if (*(char *)(param_1 + 0xe7) == '\0') {
                        uVar16 = 1;
                      }
                      else {
                        uVar16 = (uint)*(ushort *)(param_1 + 0xe8);
                      }
                      uVar16 = -uVar16;
                    }
                    uVar19 = 0;
                  }
                  *(undefined4 **)(&stack0xfffffffffffffff0 + lVar11) = param_4;
                  uVar18 = 0;
                  (&stack0xffffffffffffffe8)[lVar11] = 1;
                }
code_r0x000180151610:
                *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151618;
                FUN_180150aa0(param_1,uVar18,uVar19,uVar16);
                goto code_r0x00018015140b;
              }
code_r0x0001801514ba:
              bVar21 = bVar21 | 0x10;
            }
          }
          else if (uVar24 - 0x40 < 0x3f) {
code_r0x00018015194d:
            bVar21 = 0;
          }
code_r0x000180151aa0:
          uVar16 = iVar15 + 1;
          uVar13 = (ulonglong)uVar16;
          uVar20 = uVar20 + 1;
          *(uint *)(&stack0xfffffffffffffff8 + lVar11) = uVar16;
        } while (uVar16 < *(uint *)((longlong)auStackX_10 + lVar11));
      }
      lVar14 = *(longlong *)(&stack0x00000000 + lVar11) + 1;
      *(longlong *)(&stack0x00000000 + lVar11) = lVar14;
    } while (lVar14 < *(longlong *)((longlong)&lStackX_20 + lVar11));
    if (uVar25 != 0) {
      *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151ae9;
      FUN_180150a5c(param_1,&stack0x00000028 + lVar11,uVar25,param_4);
    }
  }
  uVar3 = *(undefined4 *)(&stack0xfffffffffffffffc + lVar11);
  *(uint *)(param_1 + 0xe0) = uVar24;
  *(byte *)(param_1 + 0xe5) = bVar23;
  *(byte *)(param_1 + 0xe6) = bVar21;
  *(char *)(param_1 + 0xe4) = (char)uVar3;
  *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151b15;
  LeaveCriticalSection(0x18085de00);
  *(undefined **)((longlong)&puStack_40 + lVar11) = &UNK_180151b2c;
  FUN_180745b60(uVar12 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar11));
  return;
}

