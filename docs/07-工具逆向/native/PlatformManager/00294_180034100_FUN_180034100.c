
/* WARNING: Instruction at (ram,0x00018003412a) overlaps instruction at (ram,0x000180034124)
    */

void FUN_180034100(void)

{
  byte *pbVar1;
  int iVar2;
  longlong lVar3;
  ulonglong *puVar4;
  longlong unaff_RBP;
  ulonglong unaff_R12;
  longlong unaff_R13;
  
  do {
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(ulonglong *)register0x00000020 = ~*(ulonglong *)register0x00000020;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_18003410d;
    func_0x00018005c80e();
    puVar4 = (ulonglong *)((longlong)register0x00000020 + 8);
    pbVar1 = (byte *)(unaff_R13 + -0x37ba7640);
    *pbVar1 = *pbVar1 << 1 | (char)*pbVar1 < '\0';
    if ((*(ulonglong *)(unaff_R13 + -0x743cffe3) & unaff_R12) == 0) {
      do {
        *(longlong *)(unaff_RBP + -0x58) = unaff_RBP + -0x18;
      } while (0x53f8 < *(short *)(unaff_RBP + -0x32));
      *(undefined8 *)(unaff_RBP + -0x48) = **(undefined8 **)(unaff_RBP + -0x58);
      if (*(short *)(unaff_RBP + -0x32) < 0x5df) {
        return;
      }
      *(int *)(unaff_RBP + -0x30) = *(int *)(unaff_RBP + -0x38) + 2;
      *(longlong *)(unaff_RBP + -0x50) = *(longlong *)(unaff_RBP + -0x48) + -0x4efa;
      if (0x72aa < *(short *)(unaff_RBP + -0x32)) {
        return;
      }
      *(undefined **)register0x00000020 = &UNK_18003423d;
      lVar3 = FUN_180746640();
      puVar4 = (ulonglong *)((longlong)register0x00000020 + -lVar3 + 8);
      *(undefined8 *)((longlong)register0x00000020 + -lVar3 + 8) =
           *(undefined8 *)(unaff_RBP + -0x50);
    }
    else {
      iVar2 = *(int *)(unaff_RBP + -0x38) + -1;
      *(int *)(unaff_RBP + -0x3c) = iVar2;
      if (iVar2 == 0) {
        *(longlong *)(unaff_RBP + -0x10) =
             *(longlong *)(unaff_RBP + -0x1c) + *(longlong *)(unaff_RBP + -0x10) + -0x8774;
        puVar4 = (ulonglong *)((longlong)register0x00000020 + 8);
      }
      else {
        iVar2 = *(int *)(unaff_RBP + -0x38) + -2;
        *(int *)(unaff_RBP + -0x40) = iVar2;
        if (iVar2 == 0) {
          return;
        }
      }
    }
    *(undefined4 *)(unaff_RBP + -0x38) = *(undefined4 *)(unaff_RBP + -0x30);
    register0x00000020 = (BADSPACEBASE *)puVar4;
  } while( true );
}

