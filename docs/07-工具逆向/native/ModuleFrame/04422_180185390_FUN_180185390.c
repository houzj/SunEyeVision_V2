
void FUN_180185390(void)

{
  void *pvVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 in_R9;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  pvVar1 = operator_new(0x50);
  uVar3 = 0;
  uVar2 = uVar3;
  if (pvVar1 != (void *)0x0) {
    uVar2 = FUN_1801b2030(pvVar1);
  }
  DAT_1802b1558 = uVar2;
  pvVar1 = operator_new(0x40);
  if (pvVar1 != (void *)0x0) {
    uVar3 = FUN_180174cd0(pvVar1,DAT_1802b1558,0,in_R9,uVar4);
  }
  DAT_1802b1560 = uVar3;
  FUN_1801940c0(FUN_1801820c0);
  return;
}

