
byte * FUN_180102710(longlong param_1,byte *param_2,longlong *param_3)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  byte *_Str1;
  
  piVar1 = (int *)(param_1 + 0xa0);
  iVar3 = *piVar1;
  _Str1 = param_2;
  while ((((uint)(int)(char)*_Str1 >> 7 & 1) == 0 && (iVar2 = isspace((uint)*_Str1), iVar2 != 0))) {
    if ((piVar1 != (int *)0x0) && (*_Str1 == 10)) {
      *piVar1 = *piVar1 + 1;
    }
    _Str1 = _Str1 + 1;
  }
  if (*_Str1 == 0) {
    *param_3 = 0;
    return _Str1;
  }
  if ((_Str1 == (byte *)&DAT_18022fb44) || (iVar2 = strncmp((char *)_Str1,"<?",2), iVar2 == 0)) {
    lVar4 = FUN_180106340(param_1,param_1 + 0x288);
LAB_1801028b8:
    param_2 = _Str1 + 2;
LAB_1801028bc:
    iVar3 = *piVar1;
  }
  else {
    if ((_Str1 == (byte *)&DAT_18022fb3c) || (iVar2 = strncmp((char *)_Str1,"<!--",4), iVar2 == 0))
    {
      lVar4 = FUN_1801063d0(param_1,param_1 + 0x288);
      param_2 = _Str1 + 4;
      goto LAB_1801028bc;
    }
    if ((_Str1 != (byte *)&DAT_18022fb50) &&
       (iVar2 = strncmp((char *)_Str1,"<![CDATA[",9), iVar2 != 0)) {
      if ((_Str1 == (byte *)&DAT_18022fb48) || (iVar2 = strncmp((char *)_Str1,"<!",2), iVar2 == 0))
      {
        lVar4 = FUN_1801064f0(param_1,param_1 + 0x288);
        goto LAB_1801028b8;
      }
      if ((_Str1 != &DAT_18022fb78) && (iVar2 = strncmp((char *)_Str1,"<",1), iVar2 != 0)) {
        lVar4 = FUN_180106460(param_1,param_1 + 0x208);
        *(int *)(lVar4 + 0x30) = *piVar1;
        *piVar1 = iVar3;
        goto LAB_1801028c4;
      }
      lVar4 = FUN_180106580(param_1,param_1 + 0x108);
      param_2 = _Str1 + 1;
      goto LAB_1801028bc;
    }
    lVar4 = FUN_180106460(param_1,param_1 + 0x208);
    param_2 = _Str1 + 9;
    iVar3 = *piVar1;
    *(undefined1 *)(lVar4 + 0x68) = 1;
  }
  *(int *)(lVar4 + 0x30) = iVar3;
LAB_1801028c4:
  *param_3 = lVar4;
  return param_2;
}

