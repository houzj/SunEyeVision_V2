
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056dfcc(undefined8 param_1,undefined4 param_2,longlong param_3,uint param_4,
                  undefined4 *param_5)

{
  uint uVar1;
  int iVar2;
  undefined4 uVar3;
  longlong lVar4;
  ulonglong uVar5;
  int *piVar6;
  longlong lVar7;
  uint uStackX_8;
  undefined4 uStackX_c;
  undefined4 auStackX_10 [2];
  short sStackX_18;
  short asStackX_1a [7];
  undefined1 uStack_20048;
  undefined1 auStack_20047 [131079];
  undefined *puStack_40;
  
  puStack_40 = &UNK_18056dfe9;
  lVar4 = FUN_180746640();
  lVar4 = -lVar4;
  uVar5 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar4);
  *(undefined4 *)((longlong)&uStackX_c + lVar4) = param_2;
  *(undefined4 *)((longlong)&uStackX_8 + lVar4) = 0;
  *(undefined2 *)((longlong)&sStackX_18 + lVar4) = 0;
  *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e031;
  func_0x000180746610((longlong)asStackX_1a + lVar4,0,0xbc);
  *(undefined4 *)((longlong)auStackX_10 + lVar4) = 0x42;
  uStack_20048 = 0;
  *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e04e;
  func_0x000180746610(auStack_20047,0,0x1ffff);
  if (param_3 != 0) {
    *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e064;
    iVar2 = FUN_180086930(param_1,(longlong)&sStackX_18 + lVar4);
    if ((((iVar2 == 0) && (*(short *)((longlong)asStackX_1a + lVar4) == 3)) &&
        (*(short *)((longlong)&sStackX_18 + lVar4) == 4)) && (0xfff < param_4)) {
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e0a1;
      func_0x0001800852fc(&uStack_20048);
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e0b7;
      FUN_180085310(&uStack_20048,0x100,(longlong)auStackX_10 + lVar4,4);
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e0cd;
      FUN_180085310(&uStack_20048,0x301,(longlong)&uStackX_c + lVar4,4);
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e0e6;
      FUN_180085310(&uStack_20048,0x300,(longlong)&sStackX_18 + lVar4,0xbe);
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e0ef;
      FUN_180085144(&uStack_20048);
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e0fc;
      uVar3 = func_0x00018056cd64((longlong)&sStackX_18 + lVar4);
      *(undefined4 *)(&stack0xfffffffffffffff8 + lVar4) = uRam0000000180855980;
      *(longlong *)(&stack0xfffffffffffffff0 + lVar4) = (longlong)&uStackX_8 + lVar4;
      *(undefined4 *)(&stack0xffffffffffffffe8 + lVar4) = 0x20000;
      *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e127;
      iVar2 = FUN_1802227f0(uVar3,&uStack_20048);
      if (iVar2 == 0) {
        *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e140;
        piVar6 = (int *)FUN_180085374(&uStack_20048,0x102,(longlong)&uStackX_8 + lVar4);
        if (((piVar6 != (int *)0x0) && (*(int *)((longlong)&uStackX_8 + lVar4) == 4)) &&
           (*piVar6 == 0)) {
          *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e165;
          lVar7 = FUN_180085374(&uStack_20048,0x702,(longlong)&uStackX_8 + lVar4);
          if (lVar7 != 0) {
            uVar1 = *(uint *)((longlong)&uStackX_8 + lVar4);
            if ((uVar1 != 0) && (uVar1 <= param_4)) {
              *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e18a;
              func_0x000180746604(param_3,lVar7,(longlong)(int)uVar1);
              *param_5 = *(undefined4 *)((longlong)&uStackX_8 + lVar4);
            }
          }
        }
      }
    }
  }
  *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18056e1b2;
  FUN_180745b60(uVar5 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar4));
  return;
}

