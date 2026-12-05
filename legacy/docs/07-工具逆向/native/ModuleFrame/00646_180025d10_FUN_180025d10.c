
void FUN_180025d10(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  uVar6 = *(longlong *)(param_2 + 0x20) - *(longlong *)(param_2 + 0x18) >> 3;
  if (uVar6 == 0) {
    *(undefined4 *)(*(longlong *)(param_2 + 8) + 0x4c) = 0xffffffff;
  }
  else {
    uVar5 = 1;
    *(undefined4 *)(*(longlong *)(**(longlong **)(param_2 + 0x18) + 8) + 0x44) = 0xffffffff;
    *(undefined4 *)(*(longlong *)(**(longlong **)(param_2 + 0x18) + 8) + 0x48) = 0xffffffff;
    if (uVar6 >> 1 != 0) {
      lVar3 = 0;
      do {
        lVar1 = uVar5 * 8;
        uVar5 = uVar5 + 1;
        *(undefined4 *)
         (*(longlong *)(*(longlong *)(lVar1 + *(longlong *)(param_2 + 0x18)) + 8) + 0x44) =
             *(undefined4 *)(*(longlong *)(lVar3 + *(longlong *)(param_2 + 0x18)) + 0x10);
        *(undefined4 *)
         (*(longlong *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + lVar1) + 8) + 0x48) =
             0xffffffff;
        lVar3 = lVar1;
      } while (uVar5 <= uVar6 >> 1);
    }
    plVar2 = *(longlong **)(*(longlong *)(param_2 + 0x18) + -8 + uVar5 * 8);
    *(int *)(*(longlong *)(*plVar2 + 8) + 0x4c) = (int)plVar2[2];
    if (uVar5 < uVar6) {
      uVar4 = uVar5 + 1;
      *(undefined4 *)
       (*(longlong *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + -8 + uVar5 * 8) + 8) + 0x48) =
           *(undefined4 *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + uVar5 * 8) + 0x10);
      while (uVar4 < uVar6) {
        uVar4 = uVar4 + 1;
        uVar5 = uVar5 + 1;
        *(undefined4 *)
         (*(longlong *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + -8 + uVar5 * 8) + 8) + 0x44) =
             0xffffffff;
        *(undefined4 *)
         (*(longlong *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + -8 + uVar5 * 8) + 8) + 0x48) =
             *(undefined4 *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + -8 + uVar4 * 8) + 0x10);
      }
      *(undefined4 *)
       (*(longlong *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + uVar5 * 8) + 8) + 0x44) =
           0xffffffff;
      *(undefined4 *)
       (*(longlong *)(*(longlong *)(*(longlong *)(param_2 + 0x18) + uVar5 * 8) + 8) + 0x48) =
           0xffffffff;
      return;
    }
  }
  return;
}

