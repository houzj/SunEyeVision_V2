
int FUN_180084870(undefined8 param_1)

{
  int iVar1;
  int iVar2;
  int aiStackX_10 [2];
  longlong *plStackX_18;
  longlong *plStackX_20;
  undefined4 uVar3;
  ulonglong in_stack_ffffffffffffff80;
  undefined4 uVar4;
  ulonglong uVar5;
  longlong *plStack_58;
  longlong *plStack_50;
  undefined2 uStack_48;
  undefined6 uStack_46;
  undefined2 uStack_40;
  undefined6 uStack_3e;
  undefined2 uStack_38;
  undefined4 uStack_36;
  undefined2 uStack_32;
  
  plStack_58 = (longlong *)func_0x0001807466ac(1);
  plStackX_18 = (longlong *)0x0;
  plStackX_20 = (longlong *)0x0;
  iVar1 = CoCreateInstance(&UNK_1807c53e8,0,1,&UNK_1807c53f8,&plStack_58);
  if (-1 < iVar1) {
    uVar5 = 0;
    in_stack_ffffffffffffff80 = in_stack_ffffffffffffff80 & 0xffffffff00000000;
    uVar3 = 0;
    iVar1 = (**(code **)(*plStack_58 + 0x18))
                      (plStack_58,&UNK_1807785d8,0,0,0,in_stack_ffffffffffffff80,0,0,&plStackX_18);
    uVar4 = (undefined4)(in_stack_ffffffffffffff80 >> 0x20);
    (**(code **)(*plStack_58 + 0x10))();
    plStack_58 = (longlong *)0x0;
    if (-1 < iVar1) {
      iVar1 = CoSetProxyBlanket(plStackX_18,10,0,0,CONCAT44(uVar3,3),CONCAT44(uVar4,3),0,
                                uVar5 & 0xffffffff00000000);
      if (iVar1 < 0) {
        (**(code **)(*plStackX_18 + 0x10))();
      }
      else {
        iVar1 = (**(code **)(*plStackX_18 + 0xa0))
                          (plStackX_18,&UNK_180778578,&UNK_180778580,0x30,0,&plStackX_20);
        (**(code **)(*plStackX_18 + 0x10))();
        plStackX_18 = (longlong *)0x0;
        if (-1 < iVar1) {
          iVar1 = -1;
          if (plStackX_20 == (longlong *)0x0) {
            return -1;
          }
          plStack_50 = (longlong *)0x0;
          do {
            aiStackX_10[0] = 0;
            uStack_48 = 0;
            uStack_46 = 0;
            uStack_40 = 0;
            uStack_3e = 0;
            uStack_38 = 0;
            uStack_36 = 0;
            uStack_32 = 0;
            (**(code **)(*plStackX_20 + 0x20))(plStackX_20,0xffffffff,1,&plStack_50,aiStackX_10);
            if (aiStackX_10[0] == 0) break;
            iVar2 = (**(code **)(*plStack_50 + 0x20))(plStack_50,&UNK_180778568,0,&uStack_48,0,0);
            (**(code **)(*plStack_50 + 0x10))();
            if (-1 < iVar2) {
              iVar1 = FUN_180084790(CONCAT62(uStack_3e,uStack_40),param_1);
              iVar1 = -(uint)(iVar1 != 0);
              VariantClear(&uStack_48);
              break;
            }
          } while (plStackX_20 != (longlong *)0x0);
          (**(code **)(*plStackX_20 + 0x10))();
          return iVar1;
        }
      }
    }
  }
  CoUninitialize();
  return iVar1;
}

