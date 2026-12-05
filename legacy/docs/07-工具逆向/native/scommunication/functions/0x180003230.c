// rea decompile_all
// name: HKR_COMM_Fini
// address: 0x180003230
// body: available
// range: 0x180003230-0x180003384 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 HKR_COMM_Fini(void)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  int iVar4;
  longlong *plVar5;
  
                    /* 0x3230  337  HKR_COMM_Fini */
  if (DAT_18001d85c != 0) {
    if (1 < DAT_18001d85c) {
      LOCK();
      DAT_18001d85c = DAT_18001d85c - 1;
      UNLOCK();
      return 0;
    }
    LOCK();
    DAT_18001d85c = DAT_18001d85c - 1;
    UNLOCK();
    iVar4 = _Mtx_lock(&DAT_18001d870);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    plVar5 = (longlong *)*DAT_18001d860;
    if (plVar5 != DAT_18001d860) {
      do {
        (**(code **)(*(longlong *)plVar5[4] + 0x58))();
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          plVar2 = (longlong *)plVar5[2];
          if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar2 + 0x19);
            plVar5 = plVar2;
            plVar2 = (longlong *)*plVar2;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar2 + 0x19);
              plVar5 = plVar2;
              plVar2 = (longlong *)*plVar2;
            }
          }
          else {
            cVar1 = *(char *)(plVar5[1] + 0x19);
            plVar3 = (longlong *)plVar5[1];
            plVar2 = plVar5;
            while ((plVar5 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar5[2]))) {
              cVar1 = *(char *)(plVar5[1] + 0x19);
              plVar3 = (longlong *)plVar5[1];
              plVar2 = plVar5;
            }
          }
        }
      } while (plVar5 != DAT_18001d860);
    }
    iVar4 = _Mtx_unlock(&DAT_18001d870);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    if (DAT_18001d650 != (undefined8 *)0x0) {
      FUN_180009460();
      if (DAT_18001d650 != (undefined8 *)0x0) {
        (**(code **)*DAT_18001d650)(DAT_18001d650,1);
      }
      DAT_18001d650 = (undefined8 *)0x0;
    }
    if (DAT_18001d648 != (undefined8 *)0x0) {
      FUN_180007a70((longlong)DAT_18001d648);
      if (DAT_18001d648 != (undefined8 *)0x0) {
        (**(code **)*DAT_18001d648)(DAT_18001d648,1);
      }
      DAT_18001d648 = (undefined8 *)0x0;
    }
  }
  return 0;
}

