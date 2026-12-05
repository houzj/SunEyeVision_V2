
void FUN_1803f8860(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined8 unaff_R12;
  undefined8 unaff_R13;
  undefined8 unaff_R15;
  
  func_0x00018046f98e();
  param_1 = param_1 + -3;
  func_0x0001803f89e3(param_1);
  param_1 = param_1 + -6;
  puVar2 = (undefined8 *)&stack0xffffffffffffffc0;
  do {
    *puVar2 = unaff_R15;
    *puVar2 = unaff_R15;
    puVar2[-1] = &UNK_1803f88e1;
    uVar1 = func_0x0001803f89a1();
    puVar2[4] = uVar1;
    puVar2[3] = &UNK_1803f88f6;
    func_0x0001803f8a76();
    puVar2[3] = unaff_R12;
    puVar2[2] = &UNK_1803f8900;
    func_0x0001803f87e0();
    puVar2[3] = &UNK_1803f8907;
    func_0x0001803f8a67();
    param_1 = param_1 + -1;
    puVar2[4] = &UNK_1803f8911;
    func_0x0001803f8831(param_1);
    puVar2[4] = unaff_R13;
    puVar2[4] = unaff_R13;
    puVar2[3] = &UNK_1803f8921;
    func_0x0001803f8b01();
    param_1 = param_1 + -1;
    puVar2[3] = unaff_R13;
    puVar2[2] = &UNK_1803f892b;
    func_0x0001803f8a2b();
    puVar2 = puVar2 + 3;
  } while( true );
}

