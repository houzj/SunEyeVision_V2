
void FUN_180104680(longlong param_1)

{
  int iVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 *puVar6;
  
  FUN_180102a40();
  iVar1 = *(int *)(param_1 + 0x104);
  do {
    if (iVar1 == 0) {
      FUN_180104930(param_1,0,0,0);
      operator_delete__(*(void **)(param_1 + 0x98));
      *(undefined8 *)(param_1 + 0x98) = 0;
      *(undefined4 *)(param_1 + 0xa4) = 0;
      return;
    }
    plVar2 = (longlong *)**(longlong **)(param_1 + 0xa8);
    if (plVar2[2] == 0) {
      (**(code **)(*(longlong *)plVar2[0xc] + 0x20))();
      lVar4 = (**(code **)(*plVar2 + 0x38))(plVar2);
      if (lVar4 == 0) {
        lVar4 = plVar2[1];
        if (0 < *(int *)(lVar4 + 0x104)) {
          puVar6 = *(undefined8 **)(lVar4 + 0xa8);
          lVar5 = 0;
          do {
            if (plVar2 == (longlong *)*puVar6) {
              *(undefined8 *)(*(longlong *)(lVar4 + 0xa8) + lVar5 * 8) =
                   *(undefined8 *)
                    (*(longlong *)(lVar4 + 0xa8) + -8 + (longlong)*(int *)(lVar4 + 0x104) * 8);
              *(int *)(lVar4 + 0x104) = *(int *)(lVar4 + 0x104) + -1;
              break;
            }
            lVar5 = lVar5 + 1;
            puVar6 = puVar6 + 1;
          } while (lVar5 < *(int *)(lVar4 + 0x104));
        }
      }
      plVar3 = (longlong *)plVar2[0xc];
      (**(code **)(*plVar2 + 0x78))(plVar2,0);
      (**(code **)(*plVar3 + 0x18))(plVar3);
    }
    else {
      FUN_180102b70();
    }
    iVar1 = *(int *)(param_1 + 0x104);
  } while( true );
}

