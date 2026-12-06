// rea decompile_all
// name: FUN_180006ec0
// address: 0x180006ec0
// body: available
// range: 0x180006ec0-0x180007048 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180006ec0(undefined8 *param_1,longlong param_2)

{
  ulonglong uVar1;
  char *pcVar2;
  char *_Buf;
  undefined8 *puVar3;
  longlong lVar4;
  char *pcVar5;
  longlong local_38;
  longlong local_30;
  
  _Buf = (char *)*param_1;
  pcVar2 = _Buf + param_1[1];
  local_38 = param_2;
  do {
    if (_Buf == pcVar2) {
      return;
    }
    pcVar5 = _Buf;
    if (*_Buf != '{') {
      pcVar5 = memchr(_Buf,0x7b,(longlong)pcVar2 - (longlong)_Buf);
      if (pcVar5 == (char *)0x0) {
        if (_Buf == pcVar2) {
          return;
        }
        FUN_180007130(&local_38,_Buf,pcVar2);
        return;
      }
      if (_Buf != pcVar5) {
        FUN_180007130(&local_38,_Buf,pcVar5);
      }
    }
    pcVar5 = pcVar5 + 1;
    if (pcVar5 == pcVar2) goto LAB_18000702d;
    if (*pcVar5 == '}') {
      FUN_180007260(param_2);
      FUN_180007380(param_2,pcVar5);
    }
    else if (*pcVar5 == '{') {
      puVar3 = *(undefined8 **)(param_2 + 0x18);
      lVar4 = puVar3[2];
      uVar1 = lVar4 + 1;
      if ((ulonglong)puVar3[3] < uVar1) {
        (**(code **)*puVar3)(puVar3,uVar1);
      }
      puVar3[2] = uVar1;
      memmove((void *)(lVar4 + puVar3[1]),pcVar5,1);
      *(undefined8 **)(param_2 + 0x18) = puVar3;
    }
    else {
      local_30 = param_2;
      pcVar5 = (char *)FUN_180007610(pcVar5,pcVar2,&local_30);
      if (pcVar5 == pcVar2) {
LAB_18000702d:
        FUN_1800023b0();
        return;
      }
      if (*pcVar5 == '}') {
        FUN_180007380(param_2,pcVar5);
      }
      else if (((*pcVar5 != ':') ||
               (pcVar5 = (char *)FUN_180007480(param_2,pcVar5 + 1,pcVar2), pcVar5 == pcVar2)) ||
              (*pcVar5 != '}')) goto LAB_18000702d;
    }
    _Buf = pcVar5 + 1;
  } while( true );
}

