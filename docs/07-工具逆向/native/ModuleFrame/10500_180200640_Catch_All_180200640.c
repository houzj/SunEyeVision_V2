
void Catch_All_180200640(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *_Memory;
  
  if (*(char *)((longlong)*(longlong **)(param_2 + 0x20) + 0x19) == '\0') {
    lVar1 = *(longlong *)(param_2 + 0x50);
    _Memory = *(longlong **)(param_2 + 0x20);
    do {
      FUN_1801acff0();
      plVar2 = (longlong *)*_Memory;
      if (*(longlong *)(lVar1 + 0x10) == 0) {
        free(_Memory);
      }
      _Memory = plVar2;
    } while (*(char *)((longlong)plVar2 + 0x19) == '\0');
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

