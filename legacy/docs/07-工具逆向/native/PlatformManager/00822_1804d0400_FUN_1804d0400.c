
/* WARNING: Control flow encountered bad instruction data */

void FUN_1804d0400(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined8 uVar1;
  code *pcVar2;
  longlong unaff_RBX;
  ulonglong unaff_RBP;
  longlong unaff_RDI;
  
  func_0x00018051ea30();
  if (unaff_RDI != 0) {
    param_3 = ~param_3;
    func_0x0001804d024a();
    uVar1 = *(undefined8 *)(unaff_RBX + 0x13);
    *(BADSPACEBASE **)((unaff_RBP & 0x4bd6) + 0x15) = register0x00000020;
    pcVar2 = (code *)swi(1);
    (*pcVar2)(param_1,uVar1,~param_3);
    return;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

