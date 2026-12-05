
void FUN_180152030(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  if (param_2 != param_3) {
    plVar4 = param_2 + 0x21;
    do {
      plVar3 = (longlong *)*plVar4;
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      plVar4[-0x1e] =
           (longlong)fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
      if ((longlong *)plVar4[-0x1d] != plVar4 + -0x1a) {
        operator_delete((longlong *)plVar4[-0x1d]);
      }
      plVar4[-0x1e] = (longlong)fmt::v5::internal::basic_buffer<char>::vftable;
      plVar3 = plVar4 + 1;
      plVar4 = plVar4 + 0x22;
    } while (plVar3 != param_3);
  }
  return;
}

