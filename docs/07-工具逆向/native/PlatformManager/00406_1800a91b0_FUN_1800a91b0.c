
/* WARNING: Instruction at (ram,0x0001800a91b8) overlaps instruction at (ram,0x0001800a91b5)
    */

void FUN_1800a91b0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int *in_RAX;
  undefined8 *puVar1;
  undefined8 unaff_R12;
  undefined8 auStack_10 [2];
  
  do {
    *(int **)((longlong)register0x00000020 + -8) = in_RAX;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1800a91ba;
    func_0x0001800c07b3(param_1,param_2,param_3,param_4);
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1800a91bf;
    func_0x0001800a935f();
    *(undefined8 *)((longlong)register0x00000020 + -8) = unaff_R12;
    *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R12;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1800a91cc;
    in_RAX = (int *)func_0x0001800a938c();
    param_1 = param_1 + -1;
    param_4 = *(undefined8 *)((longlong)register0x00000020 + 8);
    puVar1 = (undefined8 *)((longlong)register0x00000020 + 8);
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + 8);
    *puVar1 = in_RAX;
    *in_RAX = *in_RAX + (int)in_RAX;
  } while( true );
}

