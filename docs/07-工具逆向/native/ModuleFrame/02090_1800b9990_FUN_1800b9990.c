
undefined8 FUN_1800b9990(longlong param_1)

{
  int *piVar1;
  undefined8 uVar2;
  
  if (*(longlong **)(param_1 + 0x128) == (longlong *)0x0) {
    uVar2 = 0xe0000318;
  }
  else {
    piVar1 = (int *)(param_1 + 0x140);
    LOCK();
    *piVar1 = *piVar1 + 1;
    UNLOCK();
    uVar2 = (**(code **)(**(longlong **)(param_1 + 0x128) + 0x18))();
    LOCK();
    *piVar1 = *piVar1 + -1;
    UNLOCK();
  }
  return uVar2;
}

