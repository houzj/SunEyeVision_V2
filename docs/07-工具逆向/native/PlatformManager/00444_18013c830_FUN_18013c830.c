
/* WARNING: Instruction at (ram,0x00018013c839) overlaps instruction at (ram,0x00018013c838)
    */

ulonglong FUN_18013c830(void)

{
  short sVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  int iVar6;
  char *pcVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  ulonglong unaff_RBP;
  ulonglong uVar12;
  ulonglong unaff_R14;
  longlong unaff_R15;
  ulonglong auStack_10 [2];
  
  while( true ) {
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_18013c83d;
    pcVar7 = (char *)func_0x000180142783();
    unaff_R14 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f);
    if (unaff_R14 == 0) break;
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + 0x20);
    *pcVar7 = *pcVar7 + (char)pcVar7;
  }
  *(ulonglong **)(unaff_RBP + 0x15) = (ulonglong *)((longlong)register0x00000020 + 0x18);
  uVar12 = unaff_RBP & 0x2e56;
  while( true ) {
    *(ulonglong *)(uVar12 + 0x48) = uVar12 + 0xd4;
    if (*(short *)(uVar12 + 0x8a) < 0x7a20) {
      iVar6 = **(int **)(uVar12 + 0x48);
      *(int *)(uVar12 + 0x90) = *(int *)(uVar12 + 0x74) + -2;
      *(int *)(*(longlong *)(uVar12 + 0x140) + -0x3198) = iVar6 + -0x589;
      goto code_r0x00018013c888;
    }
    lVar8 = *(longlong *)(uVar12 + 200);
    lVar9 = *(longlong *)(uVar12 + 0xa0);
    sVar1 = *(short *)(uVar12 + 0x88);
    *(undefined8 *)(uVar12 - 0x40) = *(undefined8 *)(uVar12 + 0xe0);
    *(longlong *)(uVar12 - 0x48) = lVar9 + -0x6034;
    *(longlong *)(uVar12 - 0x50) = lVar8 + -0x4026;
    if (0x6461 < sVar1) break;
    if ((0x288a < *(short *)(uVar12 + 0x88)) &&
       (sVar1 = *(short *)(uVar12 + 0x88), *(ulonglong *)(uVar12 - 0x20) = uVar12 + 0x104,
       0x4073 < sVar1)) {
      return (ulonglong)(**(int **)(uVar12 - 0x20) - 0x230);
    }
    *(short *)(uVar12 + 0x8a) = -(-0x1e1f - *(short *)(uVar12 + 0x8a));
    if (*(short *)(uVar12 + 0x8a) < 0x5cfb) {
      *(undefined8 *)(uVar12 - 0x78) = 0;
      *(undefined8 *)(uVar12 - 0x80) = 0x10;
      *(undefined **)((longlong)register0x00000020 + 0x10) = &UNK_18013d2d0;
      lVar8 = FUN_180746640();
      lVar8 = -lVar8;
      *(int *)(uVar12 + 0x90) = *(int *)(uVar12 + 0x74) + -10;
      *(longlong *)(uVar12 + 0x140) = (longlong)register0x00000020 + lVar8 + 0x31b0;
      *(undefined **)((longlong)register0x00000020 + lVar8 + 0x10) = &UNK_18013d2fb;
      lVar9 = FUN_180746640();
      lVar9 = -lVar9;
      *(longlong *)(uVar12 + 0x110) = (longlong)register0x00000020 + lVar9 + lVar8 + 0x4dab;
      *(undefined **)((longlong)register0x00000020 + lVar9 + lVar8 + 0x10) = &UNK_18013d317;
      lVar10 = FUN_180746640();
      *(longlong *)(uVar12 + 0xd8) =
           *(longlong *)(uVar12 - 0x78) -
           ((*(longlong *)(uVar12 - 0x78) -
            ((longlong)register0x00000020 + ((lVar9 + lVar8 + 0x18) - lVar10))) +
           *(longlong *)(uVar12 - 0x78) + -0x7c11);
code_r0x00018013c888:
      do {
        uVar11 = (ulonglong)*(uint *)(uVar12 + 0x90);
        *(ulonglong *)(uVar12 + 0x78) = uVar11;
        *(uint *)(uVar12 + 0x74) = *(uint *)(uVar12 + 0x90);
        *(ulonglong *)(uVar12 + 0x68) = uVar11 - 0x14;
      } while (0x13 < uVar11 && uVar11 - 0x14 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018013c8bc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      uVar12 = (*(code *)(&UNK_18013d3e8 +
                         *(int *)(&UNK_18013d3e8 + *(longlong *)(uVar12 + 0x78) * 4)))
                         (*(longlong *)(uVar12 + 0x78),
                          &UNK_18013d3e8 +
                          *(int *)(&UNK_18013d3e8 + *(longlong *)(uVar12 + 0x78) * 4));
      return uVar12;
    }
  }
  lVar8 = *(longlong *)(uVar12 - 0x40);
  iVar6 = *(int *)(uVar12 + 0x124);
  *(int *)(uVar12 + 0x90) = *(int *)(uVar12 + 0x74) + 7;
  uVar2 = **(undefined4 **)(uVar12 - 0x50);
  uVar4 = *(undefined8 *)(uVar12 - 0x48);
  *(longlong *)(uVar12 - 0x60) = lVar8 + -0x2770;
  *(int *)(uVar12 - 100) = iVar6 + -0x40d5;
  uVar5 = *(undefined8 *)(uVar12 - 0x60);
  uVar3 = *(undefined4 *)(uVar12 - 100);
  *(undefined **)((longlong)register0x00000020 + -0x10) = &UNK_18013d18d;
  iVar6 = FUN_18013ba80(uVar4,uVar2,uVar5,uVar3);
  *(int *)(uVar12 + 0x104) = iVar6 + 0x230;
  goto code_r0x00018013c888;
}

