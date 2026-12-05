
undefined4 FUN_180007134(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  undefined4 uVar1;
  
  uVar1 = FUN_1800048f8(param_2,param_3,2,1,**(undefined8 **)(param_1 + 0x20),2,1,
                        (*(undefined8 **)(param_1 + 0x20))[1],0,0,0);
  (*pcRam00000001808535c8)(*(undefined8 *)(*(longlong *)(param_1 + 0x20) + 0x10),1);
  return uVar1;
}

