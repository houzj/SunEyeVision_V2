
undefined8 FUN_180090204(longlong param_1,char *param_2,int param_3)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  longlong lVar4;
  longlong lVar5;
  char acStackX_8 [8];
  
  lVar5 = 0;
  if (((param_1 == 0) || (param_2 == (char *)0x0)) ||
     (iVar2 = func_0x00018074668e(param_2), iVar2 < param_3 * 2)) {
    return 0xffffffff;
  }
  if (param_3 != 0) {
    lVar4 = -(longlong)param_2;
    do {
      pcVar3 = param_2;
      do {
        cVar1 = *pcVar3;
        if ((cVar1 < '0') || ('9' < cVar1)) {
          if ((cVar1 < 'A') || ('F' < cVar1)) {
            if (cVar1 < 'a') {
              return 0xffffffff;
            }
            if ('f' < cVar1) {
              return 0xffffffff;
            }
            cVar1 = cVar1 + -0x57;
          }
          else {
            cVar1 = cVar1 + -0x37;
          }
        }
        else {
          cVar1 = cVar1 + -0x30;
        }
        (acStackX_8 + lVar4)[(longlong)pcVar3] = cVar1;
        pcVar3 = pcVar3 + 1;
      } while (pcVar3 + lVar4 != (char *)0x2);
      param_2 = param_2 + 2;
      lVar4 = lVar4 + -2;
      *(char *)(lVar5 + param_1) = acStackX_8[0] * '\x10' + acStackX_8[1];
      lVar5 = lVar5 + 1;
    } while (lVar5 != param_3);
  }
  return 0;
}

