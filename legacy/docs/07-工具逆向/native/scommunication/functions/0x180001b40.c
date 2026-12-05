// rea decompile_all
// name: CHKR_CommunicationZeromq::operator=
// address: 0x180001b40
// body: available
// range: 0x180001b40-0x180001b5b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: class CHKR_CommunicationZeromq & __ptr64 __cdecl
   CHKR_CommunicationZeromq::operator=(class CHKR_CommunicationZeromq const & __ptr64) __ptr64 */

CHKR_CommunicationZeromq * __thiscall
CHKR_CommunicationZeromq::operator=
          (CHKR_CommunicationZeromq *this,CHKR_CommunicationZeromq *param_1)

{
                    /* 0x1b40  162  ??4CHKR_CommunicationZeromq@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  163  ??4CHKR_CommunicationZeromqDealer@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  164  ??4CHKR_CommunicationZeromqPair@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  165  ??4CHKR_CommunicationZeromqPub@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  166  ??4CHKR_CommunicationZeromqPull@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  167  ??4CHKR_CommunicationZeromqPush@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  168  ??4CHKR_CommunicationZeromqRep@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  169  ??4CHKR_CommunicationZeromqReq@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  170  ??4CHKR_CommunicationZeromqRouter@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  171  ??4CHKR_CommunicationZeromqStream@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  172  ??4CHKR_CommunicationZeromqSub@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  173  ??4CHKR_CommunicationZeromqXPub@@QEAAAEAV0@AEBV0@@Z
                       0x1b40  174  ??4CHKR_CommunicationZeromqXSub@@QEAAAEAV0@AEBV0@@Z */
  *(undefined8 *)(this + 8) = *(undefined8 *)(param_1 + 8);
  *(undefined8 *)(this + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(undefined8 *)(this + 0x18) = *(undefined8 *)(param_1 + 0x18);
  return this;
}

