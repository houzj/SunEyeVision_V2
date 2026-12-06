
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000e9b0(undefined8 param_1,undefined8 param_2,int *param_3,undefined8 param_4,int param_5
                  )

{
  sbyte sVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  longlong lVar8;
  int *piVar9;
  int iVar10;
  ulonglong uVar11;
  undefined1 *puVar12;
  ulonglong uVar13;
  uint uVar14;
  int iVar15;
  uint uVar16;
  code *pcVar17;
  uint auStackX_18 [2];
  undefined8 uStackX_20;
  undefined1 auStack_1858 [24];
  undefined1 auStack_1840 [6120];
  ulonglong uStack_58;
  undefined *puStack_48;
  
  puStack_48 = &UNK_18000e9cf;
  lVar7 = FUN_180746640();
  lVar7 = -lVar7;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc0 + lVar7);
  *(undefined8 *)(&stack0x00000030 + lVar7) = param_4;
  *(int **)(&stack0xfffffffffffffff0 + lVar7) = param_3;
  *(undefined8 *)((longlong)&uStackX_20 + lVar7) = param_2;
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ea00;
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
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ea59;
  iVar4 = FUN_18000f16c(auStack_1840);
  if (iVar4 != 0) goto code_r0x00018000eeea;
  sVar1 = (sbyte)iVar3;
  iVar15 = 1 << (sVar1 - 1U & 0x1f);
  uVar14 = 1 << sVar1;
  iVar4 = iVar15;
  if (iVar15 < (int)uVar14) {
    do {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ea8d;
      iVar5 = FUN_18000f16c(auStack_1858 + (longlong)iVar4 * 0x18);
      if (iVar5 != 0) {
        if (iVar15 < iVar4) {
          uVar11 = (ulonglong)(uint)(iVar4 - iVar15);
          puVar12 = auStack_1858 + (longlong)iVar15 * 0x18;
          do {
            *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eafa;
            FUN_18000db54(puVar12);
            puVar12 = puVar12 + 0x18;
            uVar11 = uVar11 - 1;
          } while (uVar11 != 0);
        }
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb0c;
        FUN_18000db54(auStack_1840);
        goto code_r0x00018000eeea;
      }
      iVar4 = iVar4 + 1;
    } while (iVar4 < (int)uVar14);
    param_3 = *(int **)(&stack0xfffffffffffffff0 + lVar7);
  }
  if (param_5 == 0) {
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eab6;
    iVar4 = func_0x0001800100d4();
    if (iVar4 == 0) {
      if ((*param_3 * 2 + 1 < 0x200) && (*param_3 < 0x100)) {
        pcVar17 = FUN_18000d2b8;
      }
      else {
        pcVar17 = FUN_18000ff90;
      }
      goto code_r0x00018000eb45;
    }
  }
  else {
    if (param_5 == 1) {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb26;
      func_0x00018000e81c();
      pcVar17 = FUN_18000e738;
    }
    else {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb34;
      iVar4 = FUN_180010c40(param_3,&stack0xffffffffffffffe0 + lVar7);
      if (iVar4 != 0) goto code_r0x00018000eeb7;
      pcVar17 = FUN_180010a9c;
    }
code_r0x00018000eb45:
    *(code **)(&stack0xffffffffffffffe8 + lVar7) = pcVar17;
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb54;
    iVar4 = FUN_18000f16c((longlong)&stack0x00000000 + lVar7);
    if (iVar4 == 0) {
      if (param_5 == 0) {
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb73;
        iVar4 = FUN_18000fedc((longlong)&stack0x00000000 + lVar7,param_3);
        if (iVar4 != 0) goto code_r0x00018000eead;
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb91;
        iVar4 = FUN_18001043c(param_1,(longlong)&stack0x00000000 + lVar7,param_3);
      }
      else {
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eb9d;
        FUN_180010e6c((longlong)&stack0x00000000 + lVar7,1);
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ebac;
        iVar4 = FUN_18000fd60(param_1,param_3,auStack_1840);
      }
      if (iVar4 == 0) {
        puVar12 = auStack_1858 + (longlong)iVar15 * 0x18;
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ebce;
        iVar4 = FUN_18000dce4(auStack_1840,puVar12);
        if (iVar4 == 0) {
          iVar10 = 0;
          iVar4 = iVar15;
          iVar5 = iVar15;
          if (0 < iVar3 + -1) {
            do {
              *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ebec;
              iVar6 = FUN_180010f04(puVar12,puVar12);
              if (iVar6 != 0) goto code_r0x00018000eead;
              *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ec06;
              iVar6 = (*pcVar17)(puVar12,*(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                                 *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
              if (iVar6 != 0) goto code_r0x00018000eead;
              iVar10 = iVar10 + 1;
            } while (iVar10 < iVar3 + -1);
          }
          while (iVar5 = iVar5 + 1, iVar5 < (int)uVar14) {
            *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ec4a;
            iVar10 = FUN_180010134(auStack_1858 + (longlong)iVar4 * 0x18,auStack_1840,
                                   auStack_1858 + (longlong)iVar5 * 0x18);
            if (iVar10 != 0) goto code_r0x00018000eead;
            *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ec65;
            iVar10 = (**(code **)(&stack0xffffffffffffffe8 + lVar7))
                               (auStack_1858 + (longlong)iVar5 * 0x18,
                                *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                                *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
            if (iVar10 != 0) goto code_r0x00018000eead;
            iVar4 = iVar4 + 1;
          }
          piVar9 = *(int **)((longlong)&uStackX_20 + lVar7);
          iVar10 = 0;
          uVar11 = 0;
          iVar5 = 0;
          iVar4 = 1;
          uVar16 = 0;
          lVar8 = (longlong)(*piVar9 + -1);
          *(longlong *)((longlong)&param_5 + lVar7) = lVar8;
code_r0x00018000eca1:
          iVar4 = iVar4 + -1;
          *(int *)(&stack0xfffffffffffffff8 + lVar7) = iVar4;
          uVar13 = uVar11;
          if (iVar4 == 0) {
            if (lVar8 == -1) {
              pcVar17 = *(code **)(&stack0xffffffffffffffe8 + lVar7);
              if (((iVar10 != 2) || (iVar5 < 1)) || (iVar3 = 0, iVar5 < 1))
              goto code_r0x00018000ee7b;
              goto code_r0x00018000ee0b;
            }
            iVar4 = 0x1c;
            uVar13 = (ulonglong)*(uint *)(*(longlong *)(piVar9 + 4) + lVar8 * 4);
            lVar8 = lVar8 + -1;
            *(undefined4 *)(&stack0xfffffffffffffff8 + lVar7) = 0x1c;
            *(longlong *)((longlong)&param_5 + lVar7) = lVar8;
          }
          uVar2 = (int)uVar13 * 2;
          uVar11 = (ulonglong)uVar2;
          uVar13 = uVar13 >> 0x1b;
          *(uint *)((longlong)auStackX_18 + lVar7) = uVar2;
          if ((iVar10 == 0) && ((uVar13 & 1) == 0)) goto code_r0x00018000ec9c;
          if ((iVar10 != 1) || ((uVar13 & 1) != 0)) goto code_r0x00018000ed2f;
          *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ed03;
          iVar4 = FUN_180010f04((longlong)&stack0x00000000 + lVar7,
                                (longlong)&stack0x00000000 + lVar7);
          if (iVar4 == 0) {
            *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ed20;
            iVar4 = (**(code **)(&stack0xffffffffffffffe8 + lVar7))
                              ((longlong)&stack0x00000000 + lVar7,
                               *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                               *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
            if (iVar4 == 0) goto code_r0x00018000ede2;
          }
        }
      }
      goto code_r0x00018000eead;
    }
  }
  goto code_r0x00018000eeb7;
code_r0x00018000ed2f:
  iVar5 = iVar5 + 1;
  iVar10 = 2;
  lVar8 = *(longlong *)((longlong)&param_5 + lVar7);
  uVar16 = uVar16 | ((uint)uVar13 & 1) << (sVar1 - (char)iVar5 & 0x1fU);
  piVar9 = *(int **)((longlong)&uStackX_20 + lVar7);
  if (iVar5 == iVar3) {
    pcVar17 = *(code **)(&stack0xffffffffffffffe8 + lVar7);
    iVar4 = 0;
    if (iVar3 != 0) {
      do {
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ed6c;
        iVar5 = FUN_180010f04((longlong)&stack0x00000000 + lVar7,(longlong)&stack0x00000000 + lVar7)
        ;
        if (iVar5 != 0) goto code_r0x00018000eead;
        *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ed88;
        iVar5 = (*pcVar17)((longlong)&stack0x00000000 + lVar7,
                           *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                           *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
        if (iVar5 != 0) goto code_r0x00018000eead;
        iVar4 = iVar4 + 1;
      } while (iVar4 < iVar3);
    }
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000edb3;
    iVar4 = FUN_180010134((longlong)&stack0x00000000 + lVar7,
                          auStack_1858 + (longlong)(int)uVar16 * 0x18,
                          (longlong)&stack0x00000000 + lVar7);
    if (iVar4 != 0) goto code_r0x00018000eead;
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000edcf;
    iVar4 = (*pcVar17)((longlong)&stack0x00000000 + lVar7,
                       *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                       *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
    if (iVar4 != 0) goto code_r0x00018000eead;
    iVar5 = 0;
    iVar10 = 1;
    uVar16 = 0;
code_r0x00018000ede2:
    lVar8 = *(longlong *)((longlong)&param_5 + lVar7);
    iVar4 = *(int *)(&stack0xfffffffffffffff8 + lVar7);
    uVar11 = (ulonglong)*(uint *)((longlong)auStackX_18 + lVar7);
code_r0x00018000ec9c:
    piVar9 = *(int **)((longlong)&uStackX_20 + lVar7);
  }
  goto code_r0x00018000eca1;
  while( true ) {
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ee36;
    iVar4 = (*pcVar17)((longlong)&stack0x00000000 + lVar7,
                       *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                       *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
    if (iVar4 != 0) goto code_r0x00018000eead;
    uVar16 = uVar16 * 2;
    if ((uVar16 & uVar14) != 0) {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ee57;
      iVar4 = FUN_180010134((longlong)&stack0x00000000 + lVar7,auStack_1840,
                            (longlong)&stack0x00000000 + lVar7);
      if (iVar4 != 0) goto code_r0x00018000eead;
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ee6f;
      iVar4 = (*pcVar17)((longlong)&stack0x00000000 + lVar7,
                         *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                         *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
      if (iVar4 != 0) goto code_r0x00018000eead;
    }
    iVar3 = iVar3 + 1;
    if (iVar5 <= iVar3) break;
code_r0x00018000ee0b:
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ee1a;
    iVar4 = FUN_180010f04((longlong)&stack0x00000000 + lVar7,(longlong)&stack0x00000000 + lVar7);
    if (iVar4 != 0) goto code_r0x00018000eead;
  }
code_r0x00018000ee7b:
  if (param_5 == 0) {
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000ee96;
    iVar3 = (*pcVar17)((longlong)&stack0x00000000 + lVar7,
                       *(undefined8 *)(&stack0xfffffffffffffff0 + lVar7),
                       *(undefined4 *)(&stack0xffffffffffffffe0 + lVar7));
    if (iVar3 == 0) goto code_r0x00018000ee9c;
  }
  else {
code_r0x00018000ee9c:
    *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eeab;
    func_0x00018000e82c((longlong)&stack0x00000000 + lVar7,*(undefined8 *)(&stack0x00000030 + lVar7)
                       );
  }
code_r0x00018000eead:
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eeb7;
  FUN_18000db54((longlong)&stack0x00000000 + lVar7);
code_r0x00018000eeb7:
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eec0;
  FUN_18000db54(auStack_1840);
  if (iVar15 < (int)uVar14) {
    uVar11 = (ulonglong)(uVar14 - iVar15);
    puVar12 = auStack_1858 + (longlong)iVar15 * 0x18;
    do {
      *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eedf;
      FUN_18000db54(puVar12);
      puVar12 = puVar12 + 0x18;
      uVar11 = uVar11 - 1;
    } while (uVar11 != 0);
  }
code_r0x00018000eeea:
  *(undefined **)((longlong)&puStack_48 + lVar7) = &UNK_18000eef9;
  FUN_180745b60(uStack_58 ^ (ulonglong)(&stack0xffffffffffffffc0 + lVar7));
  return;
}

