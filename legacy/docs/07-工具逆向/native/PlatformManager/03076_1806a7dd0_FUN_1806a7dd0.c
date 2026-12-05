
longlong FUN_1806a7dd0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong *plStackX_8;
  
  if ((*(longlong *)(param_1 + 0x90) == 0) &&
     (lVar2 = __Fiopen_std__YAPEAU_iobuf__PEB_WHH_Z(param_2,1,0x40,param_4,0xfffffffffffffffe),
     lVar2 != 0)) {
    *(undefined1 *)(param_1 + 0x88) = 1;
    *(undefined1 *)(param_1 + 0x82) = 0;
    __Init___basic_streambuf__WU__char_traits__W_std___std__IEAAXXZ(param_1);
    *(longlong *)(param_1 + 0x90) = lVar2;
    *(undefined4 *)(param_1 + 0x84) = uRam00000001809768f0;
    *(undefined8 *)(param_1 + 0x78) = 0;
    uVar3 = _getloc___basic_streambuf__WU__char_traits__W_std___std__QEBA_AVlocale_2_XZ
                      (param_1,&plStackX_8);
    uVar3 = FUN_1806a82b0(uVar3);
    cVar1 = _always_noconv_codecvt_base_std__QEBA_NXZ(uVar3);
    if (cVar1 == '\0') {
      *(undefined8 *)(param_1 + 0x78) = uVar3;
      __Init___basic_streambuf__WU__char_traits__W_std___std__IEAAXXZ(param_1);
    }
    else {
      *(undefined8 *)(param_1 + 0x78) = 0;
    }
    if ((plStackX_8 != (longlong *)0x0) &&
       (puVar4 = (undefined8 *)(**(code **)(*plStackX_8 + 0x10))(), puVar4 != (undefined8 *)0x0)) {
      (**(code **)*puVar4)(puVar4,1);
    }
  }
  else {
    param_1 = 0;
  }
  return param_1;
}

