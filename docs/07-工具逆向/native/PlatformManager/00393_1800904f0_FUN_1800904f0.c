
undefined4 FUN_1800904f0(undefined8 param_1,undefined8 param_2,undefined4 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  undefined4 uStackX_c;
  longlong alStackX_10 [2];
  undefined4 uStackX_24;
  undefined8 auStack_40 [4];
  undefined *puStack_20;
  
  puStack_20 = &UNK_1800904fd;
  lVar5 = FUN_180746640();
  lVar5 = -lVar5;
  *(undefined4 *)(&stack0x00001080 + lVar5) = param_3;
  *(undefined8 *)(&stack0x00001078 + lVar5) = param_2;
  *(undefined8 *)(&stack0x00001070 + lVar5) = param_1;
  *(undefined4 *)(&stack0x0000106c + lVar5) = 0;
  *(undefined8 *)(&stack0x00000030 + lVar5) = 0x1000;
  *(undefined1 **)(&stack0x00000028 + lVar5) = &stack0x00000048 + lVar5;
  *(undefined4 *)((longlong)&uStackX_24 + lVar5) = 0;
  *(undefined1 **)((longlong)alStackX_10 + lVar5 + 8) = &stack0x00001050 + lVar5;
  *(undefined **)((longlong)auStack_40 + lVar5) = &UNK_180090569;
  func_0x000180746610(&stack0x00001050 + lVar5,0,0x18);
  *(undefined **)((longlong)auStack_40 + lVar5) = &UNK_180090584;
  func_0x000180746610(*(undefined8 *)(&stack0x00000028 + lVar5),
                      *(undefined4 *)((longlong)&uStackX_24 + lVar5),
                      *(undefined8 *)(&stack0x00000030 + lVar5));
  *(undefined8 *)(&stack0x00000040 + lVar5) = *(undefined8 *)(&stack0x00000028 + lVar5);
  *(undefined8 *)(&stack0x00000038 + lVar5) = 0;
  uVar7 = *(undefined8 *)((longlong)alStackX_10 + lVar5 + 8);
  *(undefined **)((longlong)auStack_40 + lVar5) = &UNK_1800905a5;
  iVar3 = FUN_180146440(uVar7);
  *(int *)(&stack0x0000106c + lVar5) = iVar3;
  if (iVar3 == 0) {
    *(undefined **)((longlong)alStackX_10 + lVar5) = &UNK_1807c43bc;
    *(undefined4 *)((longlong)&uStackX_c + lVar5) = *(undefined4 *)(&stack0x00001080 + lVar5);
    *(undefined **)((longlong)&puStack_20 + lVar5) = &UNK_1800905e9;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    uVar7 = *(undefined8 *)((longlong)alStackX_10 + lVar5);
    *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_1800905ff;
    uVar7 = func_0x000180090850(uVar7,&stack0xffffffffffffffe8 + lVar6 + lVar5);
    uVar4 = *(undefined4 *)((longlong)&uStackX_c + lVar5);
    *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_18009061a;
    uVar4 = FUN_1801469b0(&stack0x00001050 + lVar5,uVar7,uVar4);
    *(undefined4 *)(&stack0x0000106c + lVar5) = uVar4;
    if (*(int *)(&stack0x0000106c + lVar5) == 0) {
      *(undefined4 *)(*(longlong *)(&stack0x00000040 + lVar5) + 4) = 0;
      uVar7 = *(undefined8 *)(&stack0x00001070 + lVar5);
      *(undefined1 **)(&stack0x00000000 + lVar5) = &stack0x00001050 + lVar5;
      *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_180090676;
      iVar3 = func_0x00018074668e(uVar7);
      **(int **)(&stack0x00000040 + lVar5) = iVar3 + 1;
      uVar7 = *(undefined8 *)(&stack0x00001070 + lVar5);
      lVar1 = *(longlong *)(&stack0x00000040 + lVar5);
      *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_1800906a1;
      uVar8 = func_0x0001807466a6(lVar1 + 8,uVar7);
      uVar4 = *(undefined4 *)(&stack0x00001080 + lVar5);
      uVar7 = *(undefined8 *)(&stack0x00000040 + lVar5);
      uVar2 = *(undefined8 *)(&stack0x00000000 + lVar5);
      *(undefined8 *)(&stack0xfffffffffffffff8 + lVar5) = uVar8;
      *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_1800906c1;
      uVar4 = FUN_180146ce0(uVar2,uVar7,uVar4);
      *(undefined4 *)(&stack0x0000106c + lVar5) = uVar4;
      if (*(int *)(&stack0x0000106c + lVar5) == 0) {
        uVar4 = *(undefined4 *)(&stack0x00001080 + lVar5);
        *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_180090702;
        uVar4 = FUN_1801471a0(&stack0x00001050 + lVar5,&stack0x00000038 + lVar5,uVar4);
        *(undefined4 *)(&stack0x0000106c + lVar5) = uVar4;
        if (*(int *)(&stack0x0000106c + lVar5) == 0) {
          iVar3 = **(int **)(&stack0x00000038 + lVar5);
          *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_18009074a;
          uVar7 = func_0x000180746094((longlong)(iVar3 + 5));
          **(undefined8 **)(&stack0x00001078 + lVar5) = uVar7;
          if (**(longlong **)(&stack0x00001078 + lVar5) == 0) {
            *(undefined4 *)(&stack0x0000106c + lVar5) = 0x13000031;
          }
          else {
            uVar7 = **(undefined8 **)(&stack0x00001078 + lVar5);
            iVar3 = **(int **)(&stack0x00000038 + lVar5);
            *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_18009078c;
            func_0x000180746610(uVar7,0,(longlong)(iVar3 + 5));
            lVar1 = *(longlong *)(&stack0x00000038 + lVar5);
            uVar7 = **(undefined8 **)(&stack0x00001078 + lVar5);
            *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_1800907ae;
            uVar7 = func_0x0001807466a6(uVar7,lVar1 + 8);
            *(undefined8 *)(&stack0xfffffffffffffff0 + lVar5) = uVar7;
          }
        }
        else if (*(int *)(&stack0x0000106c + lVar5) != 9) {
          *(undefined4 *)(&stack0x0000106c + lVar5) = 0x13000031;
        }
      }
      else {
        *(undefined4 *)(&stack0x0000106c + lVar5) = 0x13000031;
      }
    }
    else if (*(int *)(&stack0x0000106c + lVar5) != 9) {
      *(undefined4 *)(&stack0x0000106c + lVar5) = 0x13000031;
    }
    uVar7 = *(undefined8 *)(&stack0x00000038 + lVar5);
    *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_1800907df;
    func_0x00018074608e(uVar7);
    *(undefined **)((longlong)auStack_40 + lVar6 + lVar5) = &UNK_1800907f3;
    uVar4 = FUN_180146570(&stack0x00001050 + lVar5);
    *(undefined4 *)(&stack0x00001084 + lVar5) = *(undefined4 *)(&stack0x0000106c + lVar5);
    *(undefined4 *)(&stack0xffffffffffffffec + lVar5) = uVar4;
  }
  else {
    *(undefined4 *)(&stack0x00001084 + lVar5) = *(undefined4 *)(&stack0x0000106c + lVar5);
  }
  return *(undefined4 *)(&stack0x00001084 + lVar5);
}

