
/* WARNING: Control flow encountered bad instruction data */

void FUN_1800960e0(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined1 in_ZF;
  
  lVar1 = func_0x0001800b3b3a();
  if (!(bool)in_ZF) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  lVar1 = -lVar1;
  *(int *)(&stack0x00000f40 + lVar1) = param_4 + 0x426c;
  *(longlong *)(&stack0x00000c48 + lVar1) = param_3 + 0x48a1;
  *(longlong *)(&stack0x00001060 + lVar1) = -(-0x61e6 - param_2);
  *(longlong *)(&stack0x00000f80 + lVar1) = param_1 + 0x5697;
  *(undefined8 *)(&stack0x00001008 + lVar1) = 0x514e;
  *(undefined8 *)(&stack0x00001008 + lVar1) = 0x514e;
  *(undefined8 *)(&stack0x00001008 + lVar1) = 0x514e;
  *(undefined4 *)(&stack0x00000f08 + lVar1) = 0x15aa;
  *(undefined4 *)(&stack0x00000ca8 + lVar1) = 0x59e6;
  *(undefined4 *)(&stack0x00000f08 + lVar1) = 0x15aa;
  *(undefined4 *)(&stack0x00000f08 + lVar1) = 0x15aa;
  *(undefined4 *)(&stack0x00000f08 + lVar1) = 0x15aa;
  *(undefined4 *)(&stack0x00001028 + lVar1) = 0x132f;
  *(undefined4 *)(&stack0x00000f08 + lVar1) = 0x15aa;
  *(undefined4 *)(&stack0x00000f08 + lVar1) = 0x15aa;
  *(undefined8 *)(&stack0x00000e60 + lVar1) = 0x1808591b9;
  *(undefined8 *)(&stack0x00000e60 + lVar1) = 0x1808591b9;
  *(undefined8 *)(&stack0x00000e60 + lVar1) = 0x1808591b9;
  *(undefined8 *)(&stack0x00000e60 + lVar1) = 0x1808591b9;
  *(undefined8 *)(&stack0x00000fe8 + lVar1) = 0x18085acec;
  *(undefined8 *)(&stack0x00000fe8 + lVar1) = 0x18085acec;
  *(undefined8 *)(&stack0x00000fe8 + lVar1) = 0x18085acec;
  *(undefined8 *)(&stack0x00000dc0 + lVar1) = 0x18085a314;
  *(undefined8 *)(&stack0x00000fb0 + lVar1) = 0x180858eb9;
  *(undefined8 *)(&stack0x00000e90 + lVar1) = 0x1808537ba;
  *(undefined8 *)(&stack0x00001018 + lVar1) = 0x1808558fb;
  *(undefined8 *)(&stack0x00001018 + lVar1) = 0x1808558fb;
  *(undefined8 *)(&stack0x00001018 + lVar1) = 0x1808558fb;
  *(undefined8 *)(&stack0x00001018 + lVar1) = 0x1808558fb;
  *(undefined4 *)(&stack0x00000be8 + lVar1) = 0x16;
  *(undefined2 *)(&stack0x00000bdc + lVar1) = 0x14d;
  do {
    uVar2 = (ulonglong)*(uint *)(&stack0x00000be8 + lVar1);
    *(ulonglong *)(&stack0x00000bc0 + lVar1) = uVar2;
    *(uint *)(&stack0x00000bbc + lVar1) = *(uint *)(&stack0x00000be8 + lVar1);
    *(ulonglong *)(&stack0x00000bb0 + lVar1) = uVar2 - 0x65;
  } while (100 < uVar2 && uVar2 - 0x65 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800962f7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18009e40c + *(int *)(&UNK_18009e40c + *(longlong *)(&stack0x00000bc0 + lVar1) * 4)
            ))(*(longlong *)(&stack0x00000bc0 + lVar1),
               &UNK_18009e40c +
               *(int *)(&UNK_18009e40c + *(longlong *)(&stack0x00000bc0 + lVar1) * 4));
  return;
}

