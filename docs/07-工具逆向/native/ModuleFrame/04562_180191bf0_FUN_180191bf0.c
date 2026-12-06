
longlong FUN_180191bf0(undefined8 *param_1,char param_2,ulonglong param_3)

{
  undefined8 *puVar1;
  char *pcVar2;
  char *_MaxCount;
  char *_Buf;
  
  if ((param_3 < (ulonglong)param_1[2]) &&
     (_MaxCount = (char *)(param_1[2] - param_3), _MaxCount != (char *)0x0)) {
    puVar1 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar1 = (undefined8 *)*param_1;
    }
    _Buf = (char *)((longlong)puVar1 + param_3);
    while ((_MaxCount != (char *)0x0 &&
           (pcVar2 = memchr(_Buf,(int)param_2,(size_t)_MaxCount), pcVar2 != (char *)0x0))) {
      if (*pcVar2 == param_2) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar2 - (longlong)param_1;
      }
      _MaxCount = _Buf + (longlong)(_MaxCount + (-1 - (longlong)pcVar2));
      _Buf = pcVar2 + 1;
    }
  }
  return -1;
}

