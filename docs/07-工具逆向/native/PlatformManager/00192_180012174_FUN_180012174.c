
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180012174(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  int param_5)

{
  code *pcVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  longlong lVar8;
  int *piVar9;
  int iVar10;
  int iVar11;
  ulonglong uVar12;
  undefined1 *puVar13;
  ulonglong uVar14;
  uint uVar15;
  int iVar16;
  uint uVar17;
  undefined8 uStackX_10;
  uint auStackX_18 [2];
  longlong lStackX_20;
  undefined1 auStack_1858 [24];
  undefined1 auStack_1840 [6120];
  ulonglong uStack_58;
  undefined *puStack_48;
  
  puStack_48 = &UNK_180012193;
  lVar7 = FUN_180746640();
  lVar7 = -lVar7;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc0 + lVar7);
  *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7) = param_3;
  *(undefined8 *)((longlong)&uStackX_10 + lVar7) = param_2;
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800121c3;
  iVar3 = func_0x00018000dd54(param_2);
  if (iVar3 < 8) {
    iVar3 = 2;
  }
  else if (iVar3 < 0x25) {
    iVar3 = 3;
  }
  else if (iVar3 < 0x8d) {
    iVar3 = 4;
  }
  else if (iVar3 < 0x1c3) {
    iVar3 = 5;
  }
  else if (iVar3 < 0x518) {
    iVar3 = 6;
  }
  else {
    iVar3 = (0xdc9 < iVar3) + 7;
  }
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18001221c;
  iVar4 = FUN_18000f16c(auStack_1840);
  if (iVar4 != 0) goto code_r0x000180012652;
  iVar4 = iVar3 + -1;
  iVar16 = 1 << ((byte)iVar4 & 0x1f);
  uVar15 = 1 << (sbyte)iVar3;
  iVar10 = iVar16;
  if (iVar16 < (int)uVar15) {
    do {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012254;
      iVar5 = FUN_18000f16c(auStack_1858 + (longlong)iVar10 * 0x18);
      if (iVar5 != 0) {
        if (iVar16 < iVar10) {
          uVar12 = (ulonglong)(uint)(iVar10 - iVar16);
          puVar13 = auStack_1858 + (longlong)iVar16 * 0x18;
          do {
            *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800122c8;
            FUN_18000db54(puVar13);
            puVar13 = puVar13 + 0x18;
            uVar12 = uVar12 - 1;
          } while (uVar12 != 0);
        }
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800122da;
        FUN_18000db54(auStack_1840);
        goto code_r0x000180012652;
      }
      iVar10 = iVar10 + 1;
    } while (iVar10 < (int)uVar15);
    param_3 = *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7);
  }
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012270;
  iVar10 = FUN_18000f16c((longlong)&param_5 + lVar7);
  if (iVar10 == 0) {
    if (param_5 == 0) {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18001228f;
      iVar10 = FUN_180010dd8((longlong)&param_5 + lVar7,param_3);
      if (iVar10 == 0) {
        *(code **)(&stack0xffffffffffffffe8 + lVar7) = FUN_18001094c;
        param_3 = *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7);
code_r0x000180012304:
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012313;
        iVar10 = FUN_18000fd60(param_1,param_3,auStack_1840);
        if (iVar10 == 0) {
          puVar13 = auStack_1858 + (longlong)iVar16 * 0x18;
          *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012335;
          iVar10 = FUN_18000dce4(auStack_1840,puVar13);
          if (iVar10 == 0) {
            iVar11 = 0;
            iVar10 = iVar16;
            iVar5 = iVar16;
            if (0 < iVar4) {
              do {
                *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012351;
                iVar6 = FUN_180010f04(puVar13,puVar13);
                if (iVar6 != 0) goto code_r0x000180012615;
                *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18001236c;
                iVar6 = (**(code **)(&stack0xffffffffffffffe8 + lVar7))
                                  (puVar13,*(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),
                                   (longlong)&param_5 + lVar7);
                if (iVar6 != 0) goto code_r0x000180012615;
                iVar11 = iVar11 + 1;
              } while (iVar11 < iVar4);
            }
            while (iVar5 = iVar5 + 1, iVar5 < (int)uVar15) {
              *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800123ae;
              iVar4 = FUN_180010134(auStack_1858 + (longlong)iVar10 * 0x18,auStack_1840,
                                    auStack_1858 + (longlong)iVar5 * 0x18);
              if (iVar4 != 0) goto code_r0x000180012615;
              *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800123c9;
              iVar4 = (**(code **)(&stack0xffffffffffffffe8 + lVar7))
                                (auStack_1858 + (longlong)iVar5 * 0x18,
                                 *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),
                                 (longlong)&param_5 + lVar7);
              if (iVar4 != 0) goto code_r0x000180012615;
              iVar10 = iVar10 + 1;
            }
            *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800123e7;
            iVar4 = FUN_18000f16c(&stack0xfffffffffffffff8 + lVar7);
            if (iVar4 == 0) {
              *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800123fe;
              FUN_180010e6c(&stack0xfffffffffffffff8 + lVar7,1);
              piVar9 = *(int **)((longlong)&uStackX_10 + lVar7);
              iVar5 = 0;
              uVar12 = 0;
              iVar10 = 0;
              iVar4 = 1;
              uVar17 = 0;
              lVar8 = (longlong)(*piVar9 + -1);
              *(longlong *)((longlong)&lStackX_20 + lVar7) = lVar8;
code_r0x000180012425:
              iVar4 = iVar4 + -1;
              *(int *)(&stack0xfffffffffffffff0 + lVar7) = iVar4;
              uVar14 = uVar12;
              if (iVar4 == 0) {
                if (lVar8 == -1) {
                  if (((iVar5 != 2) || (iVar10 < 1)) || (iVar3 = 0, iVar10 < 1))
                  goto code_r0x0001800125fb;
                  pcVar1 = *(code **)(&stack0xffffffffffffffe8 + lVar7);
                  goto code_r0x00018001258f;
                }
                iVar4 = 0x1c;
                uVar14 = (ulonglong)*(uint *)(*(longlong *)(piVar9 + 4) + lVar8 * 4);
                lVar8 = lVar8 + -1;
                *(undefined4 *)(&stack0xfffffffffffffff0 + lVar7) = 0x1c;
                *(longlong *)((longlong)&lStackX_20 + lVar7) = lVar8;
              }
              uVar2 = (int)uVar14 * 2;
              uVar12 = (ulonglong)uVar2;
              uVar14 = uVar14 >> 0x1b;
              *(uint *)((longlong)auStackX_18 + lVar7) = uVar2;
              if ((iVar5 == 0) && ((uVar14 & 1) == 0)) goto code_r0x000180012420;
              if ((iVar5 != 1) || ((uVar14 & 1) != 0)) goto code_r0x0001800124b3;
              *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012487;
              iVar4 = FUN_180010f04(&stack0xfffffffffffffff8 + lVar7,
                                    &stack0xfffffffffffffff8 + lVar7);
              if (iVar4 == 0) {
                *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800124a4;
                iVar4 = (**(code **)(&stack0xffffffffffffffe8 + lVar7))
                                  (&stack0xfffffffffffffff8 + lVar7,
                                   *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),
                                   (longlong)&param_5 + lVar7);
                if (iVar4 == 0) goto code_r0x000180012566;
              }
              goto code_r0x00018001260b;
            }
          }
        }
      }
    }
    else {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800122ee;
      iVar10 = FUN_180010cbc(param_3,(longlong)&param_5 + lVar7);
      if (iVar10 == 0) {
        *(code **)(&stack0xffffffffffffffe8 + lVar7) = FUN_180010b70;
        goto code_r0x000180012304;
      }
    }
code_r0x000180012615:
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18001261f;
    FUN_18000db54((longlong)&param_5 + lVar7);
  }
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012628;
  FUN_18000db54(auStack_1840);
  if (iVar16 < (int)uVar15) {
    uVar12 = (ulonglong)(uVar15 - iVar16);
    puVar13 = auStack_1858 + (longlong)iVar16 * 0x18;
    do {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012647;
      FUN_18000db54(puVar13);
      puVar13 = puVar13 + 0x18;
      uVar12 = uVar12 - 1;
    } while (uVar12 != 0);
  }
code_r0x000180012652:
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012661;
  FUN_180745b60(uStack_58 ^ (ulonglong)(&stack0xffffffffffffffc0 + lVar7));
  return;
  while( true ) {
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800125b6;
    iVar4 = (*pcVar1)(&stack0xfffffffffffffff8 + lVar7,
                      *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),(longlong)&param_5 + lVar7);
    if (iVar4 != 0) goto code_r0x00018001260b;
    uVar17 = uVar17 * 2;
    if ((uVar17 & uVar15) != 0) {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800125d7;
      iVar4 = FUN_180010134(&stack0xfffffffffffffff8 + lVar7,auStack_1840,
                            &stack0xfffffffffffffff8 + lVar7);
      if (iVar4 != 0) goto code_r0x00018001260b;
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800125ef;
      iVar4 = (*pcVar1)(&stack0xfffffffffffffff8 + lVar7,
                        *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),(longlong)&param_5 + lVar7
                       );
      if (iVar4 != 0) goto code_r0x00018001260b;
    }
    iVar3 = iVar3 + 1;
    if (iVar10 <= iVar3) break;
code_r0x00018001258f:
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18001259e;
    iVar4 = FUN_180010f04(&stack0xfffffffffffffff8 + lVar7,&stack0xfffffffffffffff8 + lVar7);
    if (iVar4 != 0) goto code_r0x00018001260b;
  }
code_r0x0001800125fb:
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012609;
  func_0x00018000e82c(&stack0xfffffffffffffff8 + lVar7,param_4);
code_r0x00018001260b:
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012615;
  FUN_18000db54(&stack0xfffffffffffffff8 + lVar7);
  goto code_r0x000180012615;
code_r0x0001800124b3:
  iVar10 = iVar10 + 1;
  iVar5 = 2;
  lVar8 = *(longlong *)((longlong)&lStackX_20 + lVar7);
  uVar17 = uVar17 | ((uint)uVar14 & 1) << ((sbyte)iVar3 - (char)iVar10 & 0x1fU);
  piVar9 = *(int **)((longlong)&uStackX_10 + lVar7);
  if (iVar10 == iVar3) {
    pcVar1 = *(code **)(&stack0xffffffffffffffe8 + lVar7);
    iVar4 = 0;
    if (iVar3 != 0) {
      do {
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_1800124f0;
        iVar10 = FUN_180010f04(&stack0xfffffffffffffff8 + lVar7,&stack0xfffffffffffffff8 + lVar7);
        if (iVar10 != 0) goto code_r0x00018001260b;
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18001250c;
        iVar10 = (*pcVar1)(&stack0xfffffffffffffff8 + lVar7,
                           *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),
                           (longlong)&param_5 + lVar7);
        if (iVar10 != 0) goto code_r0x00018001260b;
        iVar4 = iVar4 + 1;
      } while (iVar4 < iVar3);
    }
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012537;
    iVar4 = FUN_180010134(&stack0xfffffffffffffff8 + lVar7,
                          auStack_1858 + (longlong)(int)uVar17 * 0x18,
                          &stack0xfffffffffffffff8 + lVar7);
    if (iVar4 != 0) goto code_r0x00018001260b;
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_180012553;
    iVar4 = (*pcVar1)(&stack0xfffffffffffffff8 + lVar7,
                      *(undefined8 *)(&stack0xffffffffffffffe0 + lVar7),(longlong)&param_5 + lVar7);
    if (iVar4 != 0) goto code_r0x00018001260b;
    iVar10 = 0;
    iVar5 = 1;
    uVar17 = 0;
code_r0x000180012566:
    lVar8 = *(longlong *)((longlong)&lStackX_20 + lVar7);
    iVar4 = *(int *)(&stack0xfffffffffffffff0 + lVar7);
    uVar12 = (ulonglong)*(uint *)((longlong)auStackX_18 + lVar7);
code_r0x000180012420:
    piVar9 = *(int **)((longlong)&uStackX_10 + lVar7);
  }
  goto code_r0x000180012425;
}

