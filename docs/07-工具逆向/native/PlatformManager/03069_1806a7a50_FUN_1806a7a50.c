
longlong FUN_1806a7a50(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  int iVar2;
  undefined4 uVar3;
  
  if (*(longlong *)(param_1 + 0x90) != 0) {
    if ((param_2 == 0) && (param_3 == 0)) {
      uVar3 = 4;
    }
    else {
      uVar3 = 0;
    }
    iVar2 = setvbuf(*(longlong *)(param_1 + 0x90),param_2,uVar3,param_3 * 2);
    if (iVar2 == 0) {
      uVar1 = *(undefined8 *)(param_1 + 0x90);
      *(undefined1 *)(param_1 + 0x88) = 1;
      *(undefined1 *)(param_1 + 0x82) = 0;
      __Init___basic_streambuf__WU__char_traits__W_std___std__IEAAXXZ(param_1);
      uVar3 = uRam00000001809768f0;
      *(undefined8 *)(param_1 + 0x90) = uVar1;
      *(undefined4 *)(param_1 + 0x84) = uVar3;
      *(undefined8 *)(param_1 + 0x78) = 0;
      return param_1;
    }
  }
  return 0;
}

