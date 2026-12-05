
/* WARNING: Control flow encountered bad instruction data */

void FUN_18061de60(byte param_1)

{
  longlong lVar1;
  int unaff_EBX;
  longlong *unaff_RBP;
  
  func_0x0001809b4108();
  in(0x48);
  cRam0000000000031474 = cRam0000000000031474 + -0x18;
  func_0x0001809c61c8();
  lVar1 = func_0x0001809c7128();
  *(int *)(*unaff_RBP + 0x12) =
       (*(int *)(*unaff_RBP + 0x12) - unaff_EBX) - (uint)(param_1 < *(byte *)(lVar1 + -0x425c8558));
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

