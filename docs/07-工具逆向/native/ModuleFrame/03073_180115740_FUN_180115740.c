
undefined8 FUN_180115740(longlong *param_1,longlong *param_2)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  code *pcVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong *plVar8;
  
  FUN_18001ee90(param_2);
  plVar8 = *(longlong **)*param_1;
  if (plVar8 != (longlong *)*param_1) {
    do {
      lVar2 = *param_2;
      lVar6 = FUN_18001f260();
      if (param_2[1] == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        pcVar4 = (code *)swi(3);
        uVar7 = (*pcVar4)();
        return uVar7;
      }
      param_2[1] = param_2[1] + 1;
      *(longlong *)(lVar2 + 8) = lVar6;
      **(longlong **)(lVar6 + 8) = lVar6;
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar5 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar5, cVar1 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar5 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != (longlong *)*param_1);
  }
  return 0;
}

