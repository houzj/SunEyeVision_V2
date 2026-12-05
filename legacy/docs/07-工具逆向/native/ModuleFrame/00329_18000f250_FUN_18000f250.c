
void FUN_18000f250(longlong *param_1,longlong *param_2,longlong param_3,int param_4,int param_5)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 *puVar3;
  longlong lVar4;
  undefined1 *puVar5;
  longlong lVar6;
  longlong lVar7;
  longlong *plVar8;
  
  lVar7 = (longlong)param_5;
  lVar4 = 0;
  lVar6 = (longlong)param_4;
  if (0 < lVar7) {
    plVar8 = param_2;
    do {
      if (lVar6 <= lVar4) break;
      lVar1 = *(longlong *)((param_3 - (longlong)param_2) + (longlong)plVar8);
      if (*plVar8 != lVar1) {
        FUN_180006470(*plVar8,lVar1,0,0xffffffffffffffff);
      }
      lVar4 = lVar4 + 1;
      plVar8 = plVar8 + 1;
    } while (lVar4 < lVar7);
  }
  lVar4 = *param_1;
  if (lVar7 < lVar6) {
    plVar8 = param_2 + lVar7;
    lVar6 = lVar6 - lVar7;
    do {
      puVar2 = *(undefined1 **)((longlong)plVar8 + (param_3 - (longlong)param_2));
      puVar5 = (undefined1 *)0x0;
      if (lVar4 == 0) {
        puVar3 = operator_new(0x20);
        if (puVar3 != (undefined1 *)0x0) {
          *(undefined8 *)(puVar3 + 0x18) = 0xf;
          *(undefined8 *)(puVar3 + 0x10) = 0;
          *puVar3 = 0;
          puVar5 = puVar3;
        }
      }
      else {
        puVar3 = (undefined1 *)
                 FUN_1801a49f0(lVar4,&std::
                                      basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                      ::RTTI_Type_Descriptor,0x20);
        if (puVar3 != (undefined1 *)0x0) {
          *(undefined8 *)(puVar3 + 0x18) = 0xf;
          *(undefined8 *)(puVar3 + 0x10) = 0;
          *puVar3 = 0;
          puVar5 = puVar3;
        }
        FUN_1801a4990(lVar4,puVar5,FUN_1800062c0);
      }
      if (puVar5 != puVar2) {
        FUN_180006470(puVar5,puVar2,0,0xffffffffffffffff);
      }
      *plVar8 = (longlong)puVar5;
      plVar8 = plVar8 + 1;
      lVar6 = lVar6 + -1;
    } while (lVar6 != 0);
  }
  return;
}

