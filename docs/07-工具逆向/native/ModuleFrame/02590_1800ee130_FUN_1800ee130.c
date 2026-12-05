
void FUN_1800ee130(void)

{
  void *pvVar1;
  
  pvVar1 = operator_new(0x488);
  if (pvVar1 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *(void **)pvVar1 = pvVar1;
  if ((undefined8 *)((longlong)pvVar1 + 8) != (undefined8 *)0x0) {
    *(undefined8 *)((longlong)pvVar1 + 8) = pvVar1;
  }
  if ((undefined8 *)((longlong)pvVar1 + 0x10) != (undefined8 *)0x0) {
    *(undefined8 *)((longlong)pvVar1 + 0x10) = pvVar1;
  }
  *(undefined2 *)((longlong)pvVar1 + 0x18) = 0x101;
  return;
}

