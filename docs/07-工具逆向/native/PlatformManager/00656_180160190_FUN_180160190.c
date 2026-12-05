
/* WARNING: Instruction at (ram,0x00018016019f) overlaps instruction at (ram,0x00018016019c)
    */

int FUN_180160190(void)

{
  byte *pbVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong unaff_RBP;
  undefined1 in_ZF;
  
  do {
    *(longlong *)((longlong)register0x00000020 + -8) = unaff_RBP;
    unaff_RBP = *(longlong *)((longlong)register0x00000020 + -8);
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_18016019a;
    func_0x00018017499d();
    puVar5 = (undefined8 *)((longlong)register0x00000020 + 8);
    puVar6 = (undefined8 *)((longlong)register0x00000020 + 8);
    *(undefined **)register0x00000020 = &UNK_1801601a1;
    func_0x0001c5a1c4e1();
    pbVar1 = (byte *)(unaff_RBP + -0x37ba7640);
    *pbVar1 = *pbVar1 << 1 | (char)*pbVar1 < '\0';
    if ((bool)in_ZF) {
      while (0x40fc < *(short *)(unaff_RBP + -0x32)) {
        *(longlong *)(unaff_RBP + -0x48) = unaff_RBP + -0x20;
        if (*(short *)(unaff_RBP + -0x32) < 0x510a) {
          return *(int *)(*(longlong *)(unaff_RBP + -0x48) + 0x10) + -0x3c97;
        }
      }
code_r0x000180160231:
      do {
        *(undefined2 *)(unaff_RBP + -0x4a) = 0x1d8d;
        *(longlong *)(unaff_RBP + -0x58) = unaff_RBP + -0x20;
        *(undefined **)((longlong)puVar6 + -8) = &UNK_180160251;
        lVar4 = FUN_180746640(unaff_RBP + -0x20,0x10,0x10);
        lVar4 = -lVar4;
        puVar5 = (undefined8 *)((longlong)puVar6 + lVar4);
        *(undefined4 *)((longlong)puVar6 + lVar4) = 0;
        uVar2 = *(undefined4 *)((longlong)puVar6 + lVar4);
        *(int *)(unaff_RBP + -0x30) = *(int *)(unaff_RBP + -0x38) + -1;
        *(undefined4 *)(unaff_RBP + -0x5c) = uVar2;
        *(longlong *)(unaff_RBP + -0x68) = *(longlong *)(unaff_RBP + -0x58) + 0x10;
        puVar6 = (undefined8 *)((longlong)puVar6 + lVar4);
      } while (*(short *)(unaff_RBP + -0x32) < *(short *)(unaff_RBP + -0x4a));
      **(int **)(unaff_RBP + -0x68) = *(int *)(unaff_RBP + -0x5c) + 0x3c97;
    }
    else {
      iVar3 = *(int *)(unaff_RBP + -0x38) + -1;
      *(int *)(unaff_RBP + -0x3c) = iVar3;
      puVar6 = (undefined8 *)((longlong)register0x00000020 + 8);
      if (iVar3 == 0) goto code_r0x000180160231;
      iVar3 = *(int *)(unaff_RBP + -0x38) + -2;
      *(int *)(unaff_RBP + -0x40) = iVar3;
      if (iVar3 == 0) {
        *(char *)(unaff_RBP + -0x14) =
             -(-0x58 - ((*(char *)(unaff_RBP + -0x14) + -0x6b) - (*(char *)(unaff_RBP + -0x14) + -8)
                       ));
        puVar5 = (undefined8 *)((longlong)register0x00000020 + 8);
      }
    }
    in_ZF = *(int *)(unaff_RBP + -0x30) == 0;
    *(int *)(unaff_RBP + -0x38) = *(int *)(unaff_RBP + -0x30);
    register0x00000020 = (BADSPACEBASE *)puVar5;
  } while( true );
}

