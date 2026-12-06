
int FUN_180090470(basic_streambuf<char,std::char_traits<char>_> *param_1,int param_2)

{
  __uint64 _Var1;
  basic_streambuf<char,std::char_traits<char>_> bVar2;
  void *_Src;
  undefined8 uVar3;
  char *pcVar4;
  void *_Dst;
  ulonglong uVar5;
  longlong lVar6;
  int iVar7;
  ulonglong uVar8;
  
  if ((*(uint *)(param_1 + 0x70) & 2) != 0) {
    return -1;
  }
  if (param_2 == -1) {
    return 0;
  }
  if ((*(uint *)(param_1 + 0x70) & 8) != 0) {
    uVar8 = **(ulonglong **)(param_1 + 0x40);
    if ((uVar8 != 0) && (uVar5 = *(ulonglong *)(param_1 + 0x68), uVar8 < uVar5)) {
      iVar7 = **(int **)(param_1 + 0x58);
      **(ulonglong **)(param_1 + 0x40) = uVar5;
      **(int **)(param_1 + 0x58) = (iVar7 + (int)uVar8) - (int)uVar5;
    }
  }
  uVar8 = **(ulonglong **)(param_1 + 0x40);
  if ((uVar8 != 0) && (uVar8 < (longlong)**(int **)(param_1 + 0x58) + uVar8)) {
    pcVar4 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
    *pcVar4 = (char)param_2;
    return param_2;
  }
  if (uVar8 == 0) {
    uVar8 = 0;
  }
  else {
    uVar8 = ((longlong)**(int **)(param_1 + 0x58) - **(longlong **)(param_1 + 0x18)) + uVar8;
  }
  uVar5 = uVar8 >> 1;
  if (uVar5 < 0x20) {
    uVar5 = 0x20;
  }
  else if (uVar5 == 0) {
    return -1;
  }
  do {
    if (uVar8 <= 0x7fffffff - uVar5) break;
    uVar5 = uVar5 >> 1;
  } while (uVar5 != 0);
  if (uVar5 == 0) {
    return -1;
  }
  _Var1 = uVar5 + uVar8;
  _Dst = (void *)0x0;
  if ((_Var1 != 0) && (_Dst = operator_new(_Var1), _Dst == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  _Src = (void *)**(undefined8 **)(param_1 + 0x18);
  iVar7 = (int)_Dst;
  if ((uVar8 == 0) || (memcpy(_Dst,_Src,uVar8), uVar8 == 0)) {
    *(void **)(param_1 + 0x68) = _Dst;
    **(undefined8 **)(param_1 + 0x20) = _Dst;
    **(undefined8 **)(param_1 + 0x40) = _Dst;
    **(int **)(param_1 + 0x58) = (int)_Var1;
    bVar2 = param_1[0x70];
    **(undefined8 **)(param_1 + 0x18) = _Dst;
    if (((byte)bVar2 & 4) == 0) {
      **(undefined8 **)(param_1 + 0x38) = _Dst;
      **(undefined4 **)(param_1 + 0x50) = 1;
    }
    else {
      **(undefined8 **)(param_1 + 0x38) = 0;
      **(int **)(param_1 + 0x50) = iVar7;
    }
  }
  else {
    *(longlong *)(param_1 + 0x68) =
         (longlong)_Dst + (*(longlong *)(param_1 + 0x68) - (longlong)_Src);
    lVar6 = **(longlong **)(param_1 + 0x40);
    **(longlong **)(param_1 + 0x20) =
         (longlong)_Dst + (**(longlong **)(param_1 + 0x20) - (longlong)_Src);
    lVar6 = (lVar6 - (longlong)_Src) + (longlong)_Dst;
    **(longlong **)(param_1 + 0x40) = lVar6;
    **(int **)(param_1 + 0x58) = (iVar7 - (int)lVar6) + (int)_Var1;
    if (((byte)param_1[0x70] & 4) == 0) {
      uVar3 = **(undefined8 **)(param_1 + 0x40);
      lVar6 = **(longlong **)(param_1 + 0x38);
      **(undefined8 **)(param_1 + 0x18) = _Dst;
      lVar6 = (lVar6 - (longlong)_Src) + (longlong)_Dst;
      **(longlong **)(param_1 + 0x38) = lVar6;
      **(int **)(param_1 + 0x50) = ((int)uVar3 - (int)lVar6) + 1;
    }
    else {
      **(undefined8 **)(param_1 + 0x18) = _Dst;
      **(undefined8 **)(param_1 + 0x38) = 0;
      **(int **)(param_1 + 0x50) = iVar7;
    }
  }
  if (((byte)param_1[0x70] & 1) != 0) {
    operator_delete(_Src);
  }
  *(uint *)(param_1 + 0x70) = *(uint *)(param_1 + 0x70) | 1;
  pcVar4 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
  *pcVar4 = (char)param_2;
  return param_2;
}

