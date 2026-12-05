
longlong FUN_1806a7ec0(longlong param_1)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  
  if (*(longlong *)(param_1 + 0x90) == 0) {
    lVar4 = 0;
  }
  else {
    cVar2 = FUN_1806a7f50();
    lVar4 = param_1;
    if (cVar2 == '\0') {
      lVar4 = 0;
    }
    iVar3 = fclose(*(undefined8 *)(param_1 + 0x90));
    if (iVar3 != 0) {
      lVar4 = 0;
    }
  }
  *(undefined1 *)(param_1 + 0x88) = 0;
  *(undefined1 *)(param_1 + 0x82) = 0;
  __Init___basic_streambuf__WU__char_traits__W_std___std__IEAAXXZ(param_1);
  uVar1 = uRam00000001809768f0;
  *(undefined8 *)(param_1 + 0x90) = 0;
  *(undefined4 *)(param_1 + 0x84) = uVar1;
  *(undefined8 *)(param_1 + 0x78) = 0;
  return lVar4;
}

