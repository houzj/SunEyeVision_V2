
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056d824(undefined8 param_1,undefined4 param_2,longlong param_3,longlong param_4)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined4 auStackX_8 [4];
  undefined4 uStackX_18;
  undefined4 uStackX_1c;
  undefined4 uStackX_20;
  undefined4 uStackX_24;
  undefined1 uStack_20038;
  undefined1 auStack_20037 [131079];
  undefined *puStack_30;
  
  puStack_30 = &UNK_18056d83d;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  uVar4 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffd8 + lVar3);
  *(undefined4 *)((longlong)&uStackX_24 + lVar3) = param_2;
  *(undefined4 *)((longlong)&uStackX_18 + lVar3) = 0;
  *(undefined2 *)(&stack0x00000028 + lVar3) = 0;
  *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d87e;
  func_0x000180746610(&stack0x0000002a + lVar3,0,0xbc);
  *(undefined4 *)((longlong)&uStackX_1c + lVar3) = 0;
  *(undefined4 *)((longlong)&uStackX_20 + lVar3) = 0x3e;
  uStack_20038 = 0;
  *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d8a0;
  func_0x000180746610(auStack_20037,0,0x1ffff);
  *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d8ad;
  iVar1 = FUN_180086930(param_1,&stack0x00000028 + lVar3);
  if (iVar1 == 0) {
    *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d8c2;
    iVar1 = FUN_180088b00(param_1,(longlong)&uStackX_1c + lVar3);
    if (((iVar1 == 0) && (*(short *)(&stack0x00000028 + lVar3) == 4)) &&
       (*(short *)(&stack0x0000002a + lVar3) == 3)) {
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d8ed;
      func_0x0001800852fc(&uStack_20038);
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d903;
      FUN_180085310(&uStack_20038,0x100,(longlong)&uStackX_20 + lVar3,4);
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d919;
      FUN_180085310(&uStack_20038,0x301,(longlong)&uStackX_24 + lVar3,4);
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d92f;
      FUN_180085310(&uStack_20038,0x30f,(longlong)&uStackX_1c + lVar3,4);
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d948;
      FUN_180085310(&uStack_20038,0x300,&stack0x00000028 + lVar3,0xbe);
      if (param_3 != 0) {
        *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d955;
        lVar5 = func_0x00018074668e(param_3);
        if (lVar5 != 0) {
          *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d962;
          uVar6 = func_0x00018074668e(param_3);
          if (uVar6 < 0x20) {
            *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d970;
            iVar1 = func_0x00018074668e(param_3);
            *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d985;
            FUN_180085310(&uStack_20038,0x701,param_3,iVar1 + 1);
          }
        }
      }
      if (param_4 != 0) {
        *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d992;
        lVar5 = func_0x00018074668e(param_4);
        if (lVar5 != 0) {
          *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d99f;
          iVar1 = func_0x00018074668e(param_4);
          *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d9b4;
          FUN_180085310(&uStack_20038,0x312,param_4,iVar1 + 1);
        }
      }
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d9bd;
      FUN_180085144(&uStack_20038);
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d9ca;
      uVar2 = func_0x00018056cd64(&stack0x00000028 + lVar3);
      *(undefined4 *)((longlong)auStackX_8 + lVar3) = uRam0000000180855980;
      *(longlong *)(&stack0x00000000 + lVar3) = (longlong)&uStackX_18 + lVar3;
      *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = 0x20000;
      *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056d9f5;
      iVar1 = FUN_1802227f0(uVar2,&uStack_20038);
      if (iVar1 == 0) {
        *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056da0c;
        FUN_180085374(&uStack_20038,0x102,(longlong)&uStackX_18 + lVar3);
      }
    }
  }
  *(undefined **)((longlong)&puStack_30 + lVar3) = &UNK_18056da36;
  FUN_180745b60(uVar4 ^ (ulonglong)(&stack0xffffffffffffffd8 + lVar3));
  return;
}

