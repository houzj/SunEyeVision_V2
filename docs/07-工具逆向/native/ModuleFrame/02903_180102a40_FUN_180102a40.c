
void FUN_180102a40(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 *puVar4;
  longlong lVar5;
  
  if (*(longlong *)(param_1 + 0x38) == 0) {
    *(undefined8 *)(param_1 + 0x40) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
    return;
  }
  do {
    plVar1 = *(longlong **)(param_1 + 0x38);
    *(longlong *)(param_1 + 0x38) = plVar1[10];
    if (plVar1 == *(longlong **)(param_1 + 0x40)) {
      *(longlong *)(param_1 + 0x40) = (*(longlong **)(param_1 + 0x40))[9];
    }
    if (plVar1[9] != 0) {
      *(longlong *)(plVar1[9] + 0x50) = plVar1[10];
    }
    if (plVar1[10] != 0) {
      *(longlong *)(plVar1[10] + 0x48) = plVar1[9];
    }
    plVar1[10] = 0;
    plVar1[9] = 0;
    plVar1[2] = 0;
    lVar3 = (**(code **)(*plVar1 + 0x38))(plVar1);
    if (lVar3 == 0) {
      lVar3 = plVar1[1];
      if (0 < *(int *)(lVar3 + 0x104)) {
        puVar4 = *(undefined8 **)(lVar3 + 0xa8);
        lVar5 = 0;
        do {
          if (plVar1 == (longlong *)*puVar4) {
            *(undefined8 *)(*(longlong *)(lVar3 + 0xa8) + lVar5 * 8) =
                 *(undefined8 *)
                  (*(longlong *)(lVar3 + 0xa8) + -8 + (longlong)*(int *)(lVar3 + 0x104) * 8);
            *(int *)(lVar3 + 0x104) = *(int *)(lVar3 + 0x104) + -1;
            break;
          }
          lVar5 = lVar5 + 1;
          puVar4 = puVar4 + 1;
        } while (lVar5 < *(int *)(lVar3 + 0x104));
      }
    }
    plVar2 = (longlong *)plVar1[0xc];
    (**(code **)(*plVar1 + 0x78))(plVar1,0);
    (**(code **)(*plVar2 + 0x18))(plVar2);
    if (*(longlong *)(param_1 + 0x38) == 0) {
      *(undefined8 *)(param_1 + 0x40) = 0;
      *(undefined8 *)(param_1 + 0x38) = 0;
      return;
    }
  } while( true );
}

