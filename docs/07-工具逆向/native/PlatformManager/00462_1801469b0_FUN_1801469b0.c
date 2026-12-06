
undefined4 FUN_1801469b0(longlong param_1,undefined8 param_2,int param_3)

{
  longlong lVar1;
  int iVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined4 uStack_4;
  
  lVar1 = *(longlong *)(param_1 + 0x10);
  *(undefined4 *)(lVar1 + 0x2c0) = 0;
  iVar2 = FUN_1801467e0(param_2);
  if (iVar2 == 0) {
    if (*(longlong *)(lVar1 + 0x248) == 0) {
      uVar3 = FUN_180148c2c();
      *(undefined8 *)(lVar1 + 0x248) = uVar3;
      **(undefined8 **)(lVar1 + 0x248) = 0;
      func_0x00018014f9a8(*(undefined8 *)(lVar1 + 0x248),lVar1 + 0x1c8);
      func_0x00018014a194(*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x248),
                          *(longlong *)(param_1 + 0x10) + 8,0);
      **(undefined4 **)(param_1 + 0x10) = 2;
    }
    plVar4 = (longlong *)func_0x000180746094(0x60);
    *plVar4 = 0;
    plVar4[0xb] = lVar1 + 8;
    if (param_3 != -1) {
      *plVar4 = lVar1 + 0x1c8;
      *(longlong **)(lVar1 + 0x1d0) = plVar4;
      FUN_18014fa30(lVar1 + 0x1c8,FUN_180146bb0,param_3,0);
    }
    FUN_18014aa9c(plVar4,lVar1 + 8,param_2,FUN_180146c60);
    FUN_180148e5c(*(undefined8 *)(lVar1 + 0x248),0);
    func_0x00018074608e(plVar4);
    uStack_4 = *(undefined4 *)(lVar1 + 0x2c0);
  }
  else {
    uStack_4 = 0x2000000;
  }
  return uStack_4;
}

